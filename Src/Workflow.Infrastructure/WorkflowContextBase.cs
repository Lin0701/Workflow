using Workflow.Domain.Model;
using Workflow.Infrastructure.EntityConfigurations;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;

namespace Workflow.Infrastructure
{
    public class WorkflowContextBase : DbContext, IWorkflowContext
    {
        private readonly IMediator? _mediator;
        private IDbContextTransaction? _currentTransaction;

        public IDbContextTransaction? GetCurrentTransaction() => _currentTransaction;
        public bool HasActiveTransaction => _currentTransaction != null;

        public WorkflowContextBase(DbContextOptions options, IMediator mediator) : base(options)
        {
            this._mediator = mediator;
        }

        public WorkflowContextBase(DbContextOptions options) : base(options)
        {
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            base.ConfigureConventions(configurationBuilder);

            configurationBuilder.Properties<DateTime>()
                .HaveColumnType("datetime");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            #region Identity

            modelBuilder.ApplyConfiguration(new UserEntityTypeConfiguration());

            #endregion

            #region Personnel

            modelBuilder.ApplyConfiguration(new CompanyEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new DepartmentEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new DepartmentParentEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new EmployeeCompanyEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new EmployeeEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new EmployeePositionEntityTypeConfiguration());

            #endregion

            #region Workflow

            modelBuilder.ApplyConfiguration(new SystemParameterEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new TakeNoEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new FieldTypeEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new AgentSettingEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new OrgUnitEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new RoleTypeEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new FormTemplateEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new FormInstanceEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new FieldInstanceEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new WorkflowStageInstanceEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new WorkflowSubStageInstanceEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new WorkflowStageHistoryEntityTypeConfiguration());

            #endregion
        }

        public async Task<bool> SaveEntitiesAsync(CancellationToken cancellationToken = default(CancellationToken))
        {
            if (this._mediator != null)
            {
                await this._mediator.DispatchDomainEventsAsync(this);
            }

            await base.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<IDbContextTransaction?> BeginTransactionAsync()
        {
            if (this._currentTransaction != null)
                return null;

            this._currentTransaction = await Database.BeginTransactionAsync(IsolationLevel.ReadCommitted);

            return this._currentTransaction;
        }

        public async Task CommitTransactionAsync(IDbContextTransaction transaction)
        {
            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));
            if (transaction != this._currentTransaction)
                throw new InvalidOperationException($"Transaction {transaction.TransactionId} is not current");

            try
            {
                await SaveChangesAsync();
                transaction.Commit();
            }
            catch
            {
                RollbackTransaction();
                throw;
            }
            finally
            {
                if (this._currentTransaction != null)
                {
                    this._currentTransaction.Dispose();
                    this._currentTransaction = null;
                }
            }
        }

        public void RollbackTransaction()
        {
            try
            {
                this._currentTransaction?.Rollback();
            }
            finally
            {
                if (this._currentTransaction != null)
                {
                    this._currentTransaction.Dispose();
                    this._currentTransaction = null;
                }
            }
        }
    }
}
