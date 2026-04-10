using Workflow.Domain.Model;
using GraphQL;
using GraphQL.EntityFramework;
using GraphQL.Types;

namespace Workflow.Application.Queries.GraphQL.Graphs
{
    [GraphQLMetadata(nameof(Employee))]
    public class EmployeeGraph : EfObjectGraphType<WorkflowQueryContext, Employee>
    {
        public EmployeeGraph(IEfGraphQLService<WorkflowQueryContext> graphQlService) :
            base(graphQlService)
        {

            Field(
                expression: e => e.Id,
                nullable: false,
                type: typeof(IdGraphType));

            Field(
                expression: e => e.EmployeeNo,
                nullable: false,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.Cname,
                nullable: false,
                type: typeof(StringGraphType));

            Field(
                name: "idNumber",
                expression: e => e.IDNumber,
                nullable: false,
                type: typeof(StringGraphType));

            Field(
                expression: e => e.Birthday,
                nullable: true,
                type: typeof(DateTimeGraphType));

            Field(
                expression: e => e.PauseDay,
                nullable: false,
                type: typeof(IntGraphType));

            Field(
                expression: e => e.CardCode,
                nullable: false,
                type: typeof(StringGraphType));


            AddNavigationListField(
                name: "employeeCompanies",
                includeNames: new[] { "EmployeeCompanies" },
                resolve: context => context.Source.EmployeeCompanies);

            AddNavigationListField(
                name: "roleTypes",
                includeNames: new[] { "RoleTypes" },
                resolve: context => context.Source.RoleTypes);
        }
    }
}