using Workflow.Domain.Model;
using GraphQL;
using GraphQL.EntityFramework;
using GraphQL.Types;

namespace Workflow.Application.Queries.GraphQL.Graphs
{
    [GraphQLMetadata(nameof(WorkflowStageInstance))]
    public class WorkflowStageInstanceGraph : EfObjectGraphType<WorkflowQueryContext, WorkflowStageInstance>
    {
        public WorkflowStageInstanceGraph(IEfGraphQLService<WorkflowQueryContext> graphQlService) :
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
                expression: e => e.StageType,
                nullable: false,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.StageOrder,
                nullable: false,
                type: typeof(IntGraphType));

            Field(
                expression: e => e.ApprovalType,
                nullable: false,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.TargetStageOrder,
                nullable: false,
                type: typeof(IntGraphType));

            Field(
                expression: e => e.TargetStageType,
                nullable: false,
                type: typeof(StringGraphType));

            AddNavigationField(
                name: "formInstance",
                includeNames: new[] { "FormInstance" },
                resolve: context => context.Source.FormInstance);

            AddNavigationListField(
                name: "workflowSubStageInstances",
                includeNames: new[] { "WorkflowSubStageInstances" },
                resolve: context => context.Source.WorkflowSubStageInstances);
        }
    }
}