using Workflow.Domain.Model;
using GraphQL;
using GraphQL.EntityFramework;
using GraphQL.Types;

namespace Workflow.Application.Queries.GraphQL.Graphs
{
    [GraphQLMetadata(nameof(DepartmentParent))]
    public class DepartmentParentGraph : EfObjectGraphType<WorkflowQueryContext, DepartmentParent>
    {
        public DepartmentParentGraph(IEfGraphQLService<WorkflowQueryContext> graphQlService) :
            base(graphQlService)
        {
            Field(
                expression: e => e.Id,
                nullable: false,
                type: typeof(IdGraphType));

            Field(
                expression: e => e.Name,
                nullable: false,
                type: typeof(StringGraphType));
        }
    }
}