using GraphQL;
using GraphQL.EntityFramework;
using GraphQL.Types;
using Workflow.Domain.Model;

namespace Workflow.Application.Queries.GraphQL.Graphs
{
    [GraphQLMetadata(nameof(RoleType))]
    public class RoleTypeGraph : EfObjectGraphType<WorkflowQueryContext, RoleType>
    {
        public RoleTypeGraph(IEfGraphQLService<WorkflowQueryContext> graphQlService) :
            base(graphQlService)
        {
            Field(
                expression: e => e.Id,
                nullable: false,
                type: typeof(IdGraphType));

            Field(
                expression: e => e.RoleName,
                nullable: false,
                type: typeof(StringGraphType));

            AddNavigationListField(
                name: "employees",
                includeNames: new[] { "Employees" },
                resolve: context => context.Source.Employees);
        }
    }
}