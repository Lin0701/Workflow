using Workflow.Domain.Model;
using GraphQL;
using GraphQL.EntityFramework;
using GraphQL.Types;

namespace Workflow.Application.Queries.GraphQL.Graphs
{
    [GraphQLMetadata(nameof(FieldInstance))]
    public class FieldInstanceGraph : EfObjectGraphType<WorkflowQueryContext, FieldInstance>
    {
        public FieldInstanceGraph(IEfGraphQLService<WorkflowQueryContext> graphQlService) :
            base(graphQlService)
        {
            Field(
                expression: e => e.Id,
                nullable: false,
                type: typeof(IdGraphType));

            Field(
                expression: e => e.Label,
                nullable: false,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.Name,
                nullable: false,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.Value,
                nullable: false,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.FieldSettingJson,
                nullable: false,
                type: typeof(StringGraphType));

            AddNavigationField(
                name: "formInstance",
                includeNames: new[] { "FormInstance" },
                resolve: context => context.Source.FormInstance);
        }
    }
}