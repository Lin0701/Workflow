using Workflow.Domain.Model;
using GraphQL;
using GraphQL.EntityFramework;
using GraphQL.Types;

namespace Workflow.Application.Queries.GraphQL.Graphs
{
    [GraphQLMetadata(nameof(AgentSetting))]
    public class AgentSettingGraph : EfObjectGraphType<WorkflowQueryContext, AgentSetting>
    {
        public AgentSettingGraph(IEfGraphQLService<WorkflowQueryContext> graphQlService) :
            base(graphQlService)
        {
            Field(
                expression: e => e.Id,
                nullable: false,
                type: typeof(IdGraphType));

            Field(
                expression: e => e.Reason,
                nullable: false,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.StartDate,
                nullable: false,
                type: typeof(DateTimeGraphType));

            Field(
                expression: e => e.EndDate,
                nullable: false,
                type: typeof(DateTimeGraphType));

            Field(
                expression: e => e.FormTemplateIdsJson,
                nullable: false,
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
               name: "approver",
               includeNames: new[] { "Approver" },
               resolve: context => context.Source.Approver);

            AddNavigationField(
               name: "agent",
               includeNames: new[] { "Agent" },
               resolve: context => context.Source.Agent);

            AddNavigationField(
               name: "crUser",
               includeNames: new[] { "CRUser" },
               resolve: context => context.Source.CRUser);

            AddNavigationField(
               name: "mdUser",
               includeNames: new[] { "MDUser" },
               resolve: context => context.Source.MDUser);
        }
    }
}