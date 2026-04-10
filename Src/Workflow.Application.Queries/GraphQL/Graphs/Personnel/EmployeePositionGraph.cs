using Workflow.Domain.Model;
using GraphQL;
using GraphQL.EntityFramework;
using GraphQL.Types;

namespace Workflow.Application.Queries.GraphQL.Graphs
{
    [GraphQLMetadata(nameof(EmployeePosition))]
    public class EmployeePositionGraph : EfObjectGraphType<WorkflowQueryContext, EmployeePosition>
    {
        public EmployeePositionGraph(IEfGraphQLService<WorkflowQueryContext> graphQlService) :
            base(graphQlService)
        {
            Field(
                expression: e => e.Id, 
                nullable: false, 
                type: typeof(IdGraphType));

            Field(
                expression: e => e.PositionName,
                nullable: false,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.Code,
                nullable: false,
                type: typeof(StringGraphType));

            AddNavigationField(
                name: "employeePositionKind",
                nullable: true,
                includeNames: new[] { "EmployeePositionKind" },
                resolve: context => context.Source.EmployeePositionKind);
        }
    }
}