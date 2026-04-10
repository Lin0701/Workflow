using Workflow.Domain.Model;
using GraphQL;
using GraphQL.EntityFramework;
using GraphQL.Types;

namespace Workflow.Application.Queries.GraphQL.Graphs
{
    [GraphQLMetadata(nameof(WorkflowSubStageInstance))]
    public class WorkflowSubStageInstanceGraph : EfObjectGraphType<WorkflowQueryContext, WorkflowSubStageInstance>
    {
        public WorkflowSubStageInstanceGraph(IEfGraphQLService<WorkflowQueryContext> graphQlService) :
            base(graphQlService)
        {
            Field(
                expression: e => e.Id,
                nullable: false,
                type: typeof(IdGraphType));

            Field(
                expression: e => e.SubStageName,
                nullable: false,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.ReviewLevel,
                nullable: false,
                type: typeof(IntGraphType));

            Field(
                expression: e => e.ReviewStatus,
                nullable: false,
                type: typeof(IntGraphType));

            Field(
                expression: e => e.ActionNumber,
                nullable: false,
                type: typeof(IntGraphType));

            Field(
                expression: e => e.EmailNotify,
                nullable: false,
                type: typeof(BooleanGraphType));

            Field(
                expression: e => e.TeamPlusNotify,
                nullable: false,
                type: typeof(BooleanGraphType));

            Field(
                expression: e => e.ApprovalRulesJson,
                nullable: false,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.ApproversJson,
                nullable: false,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.FieldPermissionsJson,
                nullable: false,
                type: typeof(StringGraphType));

            AddNavigationField(
                name: "workflowStageInstance",
                includeNames: new[] { "WorkflowStageInstance" },
                resolve: context => context.Source.WorkflowStageInstance);

            AddNavigationListField(
                name: "workflowStageHistoys",
                includeNames: new[] { "WorkflowStageHistoys" },
                resolve: context => context.Source.WorkflowStageHistoys);
        }
    }
}