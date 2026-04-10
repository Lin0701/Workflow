using Workflow.Domain.Model;
using GraphQL;
using GraphQL.EntityFramework;
using GraphQL.Types;

namespace Workflow.Application.Queries.GraphQL.Graphs
{
    [GraphQLMetadata(nameof(OrgUnit))]
    public class OrgUnitGraph : EfObjectGraphType<WorkflowQueryContext, OrgUnit>
    {
        public OrgUnitGraph(IEfGraphQLService<WorkflowQueryContext> graphQlService) :
            base(graphQlService)
        {
            Field(
                expression: e => e.Id,
                nullable: false,
                type: typeof(IdGraphType));

            Field(
                expression: e => e.DepartmentParentId,
                nullable: true,
                type: typeof(IdGraphType));

            Field(
                expression: e => e.Icon,
                nullable: false,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.Color,
                nullable: false,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.TiasLevel,
                nullable: true,
                type: typeof(IntGraphType));

            AddNavigationField(
                name: "department",
                includeNames: new[] { "Department" },
                resolve: context => context.Source.Department);
        }
    }
}