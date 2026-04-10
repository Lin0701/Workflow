using Workflow.Domain.Model;
using GraphQL;
using GraphQL.EntityFramework;
using GraphQL.Types;

namespace Workflow.Application.Queries.GraphQL.Graphs
{
    [GraphQLMetadata(nameof(EmployeePositionKind))]
    public class EmployeePositionKindGraph : EfObjectGraphType<WorkflowQueryContext, EmployeePositionKind>
    {
        public EmployeePositionKindGraph(IEfGraphQLService<WorkflowQueryContext> graphQlService) :
            base(graphQlService)
        {
            Field(
                expression: e => e.Id, 
                nullable: false, 
                type: typeof(IdGraphType));

            Field(
                expression: e => e.PositionKindName,
                nullable: false,
                type: typeof(StringGraphType));
        }
    }
}