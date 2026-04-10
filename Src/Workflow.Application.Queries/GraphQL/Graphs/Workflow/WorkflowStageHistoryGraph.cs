using Workflow.Domain.Model;
using GraphQL;
using GraphQL.EntityFramework;
using GraphQL.Types;

namespace Workflow.Application.Queries.GraphQL.Graphs
{
    [GraphQLMetadata(nameof(WorkflowStageHistory))]
    public class WorkflowStageHistoryGraph : EfObjectGraphType<WorkflowQueryContext, WorkflowStageHistory>
    {
        public WorkflowStageHistoryGraph(IEfGraphQLService<WorkflowQueryContext> graphQlService) :
            base(graphQlService)
        {
            Field(
                expression: e => e.Id,
                nullable: false,
                type: typeof(IdGraphType));

            Field(
                expression: e => e.StageName,
                nullable: false,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.ActionName,
                nullable: false,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.Comment,
                nullable: false,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.ApproverJson,
                nullable: false,
                type: typeof(StringGraphType));

            Field(
                name: "crDate",
                expression: e => e.CRDate,
                nullable: false,
                type: typeof(DateTimeGraphType));

            AddNavigationField(
                name: "crUser",
                includeNames: new[] { "CRUser" },
                resolve: context => context.Source.CRUser);

            AddNavigationField(
                name: "workflowSubStageInstance",
                includeNames: new[] { "WorkflowSubStageInstance" },
                resolve: context => context.Source.WorkflowSubStageInstance);

            AddNavigationField(
                name: "formInstance",
                includeNames: new[] { "FormInstance" },
                resolve: context => context.Source.FormInstance);
        }
    }
}