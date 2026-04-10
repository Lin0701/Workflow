using Workflow.Domain.Model;
using GraphQL;
using GraphQL.EntityFramework;
using GraphQL.Types;

namespace Workflow.Application.Queries.GraphQL.Graphs
{
    [GraphQLMetadata(nameof(FormInstance))]
    public class FormInstanceGraph : EfObjectGraphType<WorkflowQueryContext, FormInstance>
    {
        public FormInstanceGraph(IEfGraphQLService<WorkflowQueryContext> graphQlService) :
            base(graphQlService)
        {
            Field(
                expression: e => e.Id,
                nullable: false,
                type: typeof(IdGraphType));

            Field(
                expression: e => e.FormName,
                nullable: false,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.FormNo,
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
                expression: e => e.StageOrder,
                nullable: false,
                type: typeof(IntGraphType));

            Field(
                expression: e => e.Status,
                nullable: false,
                type: typeof(IntGraphType));

            Field(
                expression: e => e.IsFinished,
                nullable: false,
                type: typeof(BooleanGraphType));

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

            AddNavigationField(
                name: "formTempalte",
                includeNames: new[] { "FormTemplate" },
                resolve: context => context.Source.FormTemplate);

            AddNavigationListField(
                name: "fieldInstances",
                includeNames: new[] { "FieldInstances" },
                resolve: context => context.Source.FieldInstances);

            AddNavigationListField(
                name: "workflowStageInstances",
                includeNames: new[] { "WorkflowStageInstances" },
                resolve: context => context.Source.WorkflowStageInstances);

            AddNavigationListField(
                name: "workflowStageHistorys",
                includeNames: new[] { "WorkflowStageHistorys" },
                resolve: context => context.Source.WorkflowStageHistorys);

        }
    }
}