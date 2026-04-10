using Workflow.Domain.Model;
using GraphQL;
using GraphQL.EntityFramework;
using GraphQL.Types;

namespace Workflow.Application.Queries.GraphQL.Graphs
{
    [GraphQLMetadata(nameof(SystemParameter))]
    public class SystemParameterGraph : EfObjectGraphType<WorkflowQueryContext, SystemParameter>
    {
        public SystemParameterGraph(IEfGraphQLService<WorkflowQueryContext> graphQlService) :
            base(graphQlService)
        {
            Field(
                expression: e => e.Id,
                nullable: false,
                type: typeof(IdGraphType));

            Field(
                expression: e => e.Type,
                nullable: false,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.Value,
                nullable: true,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.ParentId,
                nullable: true,
                type: typeof(IdGraphType));

            Field(
                expression: e => e.Text,
                nullable: false,
                type: typeof(StringGraphType));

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

            Field(
                expression: e => e.Status,
                nullable: false,
                type: typeof(IntGraphType));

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