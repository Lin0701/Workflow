using Workflow.Domain.Model;
using GraphQL;
using GraphQL.EntityFramework;
using GraphQL.Types;

namespace Workflow.Application.Queries.GraphQL.Graphs
{
    [GraphQLMetadata(nameof(EmployeeCompany))]
    public class EmployeeCompanyGraph : EfObjectGraphType<WorkflowQueryContext, EmployeeCompany>
    {
        public EmployeeCompanyGraph(IEfGraphQLService<WorkflowQueryContext> graphQlService) :
            base(graphQlService)
        {

            Field(
                expression: e => e.Id,
                nullable: false,
                type: typeof(IdGraphType));

            Field(
                name: "pause1",
                expression: e => e.Pause1,
                nullable: true,
                type: typeof(DateTimeGraphType));

            Field(
                name: "resume1",
                expression: e => e.Resume1,
                nullable: true,
                type: typeof(DateTimeGraphType));

            Field(
                name: "pause2",
                expression: e => e.Pause2,
                nullable: true,
                type: typeof(DateTimeGraphType));

            Field(
                name: "resume2",
                expression: e => e.Resume2,
                nullable: true,
                type: typeof(DateTimeGraphType));

            Field(
                name: "active",
                expression: e => e.Active,
                nullable: false,
                type: typeof(IntGraphType));

            Field(
                name: "statusId",
                expression: e => e.StatusId,
                nullable: false,
                type: typeof(IntGraphType));

            Field(
                name: "takeOffice",
                expression: e => e.TakeOffice,
                nullable: false,
                type: typeof(DateTimeGraphType));

            Field(
                name: "leaveOffice",
                expression: e => e.LeaveOffice,
                nullable: false,
                type: typeof(DateTimeGraphType));

            AddNavigationField(
                name: "employee",
                includeNames: new[] { "Employee" },
                resolve: context => context.Source.Employee);

            AddNavigationField(
                name: "company",
                includeNames: new[] { "Company" },
                resolve: context => context.Source.Company);

            AddNavigationField(
                name: "department",
                includeNames: new[] { "Department" },
                resolve: context => context.Source.Department);

            AddNavigationField(
                name: "employeePosition",
                includeNames: new[] { "EmployeePosition" },
                resolve: context => context.Source.EmployeePosition);
        }
    }
}