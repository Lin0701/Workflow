using Workflow.Domain.Model;
using GraphQL;
using GraphQL.EntityFramework;
using GraphQL.Types;

namespace Workflow.Application.Queries.GraphQL.Graphs
{
    [GraphQLMetadata(nameof(FormTemplate))]
    public class FormTemplateGraph : EfObjectGraphType<WorkflowQueryContext, FormTemplate>
    {
        public FormTemplateGraph(IEfGraphQLService<WorkflowQueryContext> graphQlService) :
            base(graphQlService)
        {
            Field(
                expression: e => e.Id,
                nullable: false,
                type: typeof(IdGraphType));

            Field(
                expression: e => e.FormTemplateName,
                nullable: false,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.Description,
                nullable: false,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.Version,
                nullable: false,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.FieldJson,
                nullable: true,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.WorkflowJson,
                nullable: true,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.Status,
                nullable: false,
                type: typeof(IntGraphType));

            Field(
                name: "crDate",
                expression: e => e.CRDate,
                nullable: false,
                type: typeof(DateTimeGraphType));

            Field(
                name: "mdDate",
                expression: e => e.MDDate,
                nullable: false,
                type: typeof(DateTimeGraphType));

            AddNavigationField(
                name: "crUser",
                includeNames: new[] { "CRUser" },
                resolve: context => context.Source.CRUser);

            AddNavigationField(
                name: "mdUser",
                includeNames: new[] { "MDUser" },
                resolve: context => context.Source.MDUser);

            AddNavigationField(
                name: "department",
                includeNames: new[] { "Department" },
                resolve: context => context.Source.Department);
        }
    }
}