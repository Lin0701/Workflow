using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Workflow.Infrastructure;
using Serilog.Context;

namespace Workflow.Application.Behaviors
{
    public class TransactionBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        private readonly WorkflowContext _dbContext;
        private readonly ILogger<TransactionBehaviour<TRequest, TResponse>> _logger;

        public TransactionBehaviour(
            WorkflowContext dbContext,
            ILogger<TransactionBehaviour<TRequest, TResponse>> logger
            )
        {
            this._dbContext = dbContext;
            this._logger = logger;
        }

        public async Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken, RequestHandlerDelegate<TResponse> next)
        {
            var response = default(TResponse)!;
            var typeName = request.GetGenericTypeName();

            try
            {
                if (this._dbContext.HasActiveTransaction)
                {
                    return await next();
                }

                var strategy = this._dbContext.Database.CreateExecutionStrategy();

                await strategy.ExecuteAsync(async () =>
                {
                    using (var transaction = await _dbContext.BeginTransactionAsync())
                    {
                        using (LogContext.PushProperty("TransactionContext", transaction?.TransactionId))
                        {
                            this._logger.LogInformation("----- Begin transaction {TransactionId} for {CommandName} ({@Command})", transaction?.TransactionId, typeName, request);

                            response = await next();

                            this._logger.LogInformation("----- Commit transaction {TransactionId} for {CommandName}", transaction?.TransactionId, typeName);

                            await this._dbContext.CommitTransactionAsync(transaction!);
                        }
                    }
                });

                return response;
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "ERROR Handling transaction for {CommandName} ({@Command})", typeName, request);
                throw;
            }
        }
    }
}
