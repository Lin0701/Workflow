using Workflow.Domain.Model;
using GraphQL;
using GraphQL.EntityFramework;
using GraphQL.Types;

namespace Workflow.Application.Queries.GraphQL.Graphs
{
    [GraphQLMetadata(nameof(Department))]
    public class DepartmentGraph : EfObjectGraphType<WorkflowQueryContext, Department>
    {
        public DepartmentGraph(IEfGraphQLService<WorkflowQueryContext> graphQlService) :
            base(graphQlService)
        {
            Field(
                expression: e => e.Id,
                nullable: false,
                type: typeof(IdGraphType));

            Field(
                expression: e => e.DepartmentNo,
                nullable: false,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.DepartmentName,
                nullable: false,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.DepartmentCode,
                nullable: false,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.Status,
                nullable: false,
                type: typeof(IntGraphType));

            AddNavigationField(
                name: "departmentParent",
                includeNames: new[] { "DepartmentParent" },
                resolve: context => context.Source.DepartmentParent);

            AddNavigationField(
                name: "orgUnit",
                includeNames: new[] { "OrgUnit" },
                resolve: context => context.Source.OrgUnit);

            AddNavigationListField(
                name: "employeeCompanys",
                includeNames: new[] { "EmployeeCompanys" },
                resolve: context => context.Source.EmployeeCompanys);
        }
    }
}