using Workflow.Domain.Model;
using GraphQL;
using GraphQL.EntityFramework;
using GraphQL.Types;

namespace Workflow.Application.Queries.GraphQL.Graphs
{
    [GraphQLMetadata(nameof(Company))]
    public class CompanyGraph : EfObjectGraphType<WorkflowQueryContext, Company>
    {
        public CompanyGraph(IEfGraphQLService<WorkflowQueryContext> graphQlService) :
            base(graphQlService)
        {
            Field(
                expression: e => e.Id,
                nullable: false,
                type: typeof(IdGraphType));

            Field(
                expression: e => e.CmpName,
                nullable: false,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.CmpShort,
                nullable: false,
                type: typeof(StringGraphType));
        }
    }
}