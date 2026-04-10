using Workflow.Domain.Model;
using GraphQL;
using GraphQL.EntityFramework;
using GraphQL.Types;

namespace Workflow.Application.Queries.GraphQL.Graphs
{
    [GraphQLMetadata(nameof(User))]
    public class UserGraph : EfObjectGraphType<WorkflowQueryContext, User>
    {
        public UserGraph(IEfGraphQLService<WorkflowQueryContext> graphQlService) :
            base(graphQlService)
        {
            Field(
                expression: e => e.Id,
                nullable: false,
                type: typeof(IdGraphType));

            Field(
                expression: e => e.Account,
                nullable: false,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.Name,
                nullable: false,
                type: typeof(StringGraphType));


            AddNavigationField(
                name: "employee",
                nullable: true,
                includeNames: new[] { "Employee" },
                resolve: context => context.Source.Employee);
        }
    }
}