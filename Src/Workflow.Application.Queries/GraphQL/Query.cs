using Workflow.Application.Queries.GraphQL.Graphs;
using Workflow.Domain.Model;
using GraphQL.EntityFramework;

namespace Workflow.Application.Queries.GraphQL
{
    public class Query : QueryGraphType<WorkflowQueryContext>
    {
        public Query(IEfGraphQLService<WorkflowQueryContext> efGraphQlService) :
            base(efGraphQlService)
        {
            #region Identity

            AddQueryField(
                name: "users",
                resolve: context => context.DbContext.Set<User>());

            AddQueryConnectionField(
                name: "usersConnection",
                resolve: context => context.DbContext.Set<User>());

            #endregion

            #region Personnel

            AddQueryField(
                name: "companies",
                resolve: context => context.DbContext.Set<Company>());

            AddQueryConnectionField(
                name: "companiesConnection",
                resolve: context => context.DbContext.Set<Company>());

            AddQueryField(
                name: "employeeCompanys",
                resolve: context => context.DbContext.Set<EmployeeCompany>());

            AddQueryConnectionField(
                name: "employeeCompanysConnection",
                resolve: context => context.DbContext.Set<EmployeeCompany>());

            AddQueryField(
                name: "employees",
                resolve: context => context.DbContext.Set<Employee>());

            AddQueryConnectionField(
                name: "employeesConnection",
                resolve: context => context.DbContext.Set<Employee>());

            AddQueryField(
                name: "employeePositions",
                resolve: context => context.DbContext.Set<EmployeePosition>());

            AddQueryConnectionField(
                name: "employeePositionsConnection",
                resolve: context => context.DbContext.Set<EmployeePosition>());

            AddQueryField(
                name: "employeePositionKinds",
                resolve: context => context.DbContext.Set<EmployeePositionKind>());

            AddQueryConnectionField(
                name: "employeePositionKindsConnection",
                resolve: context => context.DbContext.Set<EmployeePositionKind>());

            AddQueryField(
                name: "departments",
                resolve: context => context.DbContext.Set<Department>());
            AddQueryConnectionField(
                name: "departmentsConnection",
                resolve: context => context.DbContext.Set<Department>());

            AddQueryField(
                name: "departmentParent",
                resolve: context => context.DbContext.Set<DepartmentParent>());
            AddQueryConnectionField(
                name: "departmentParentConnection",
                resolve: context => context.DbContext.Set<DepartmentParent>());

            #endregion

            #region Workflow

            AddQueryField(
                name: "systemParameter",
                resolve: context => context.DbContext.Set<SystemParameter>());

            AddQueryConnectionField(
                name: "systemParameterConnection",
                resolve: context => context.DbContext.Set<SystemParameter>());

            AddQueryField(
                name: "fieldType",
                resolve: context => context.DbContext.Set<FieldType>());
            AddQueryConnectionField(
                name: "fieldTypeConnection",
                resolve: context => context.DbContext.Set<FieldType>());

            AddQueryField(
                name: "agentSetting",
                resolve: context => context.DbContext.Set<AgentSetting>());
            AddQueryConnectionField(
                name: "agentSettingConnection",
                resolve: context => context.DbContext.Set<AgentSetting>());

            AddQueryField(
                name: "orgUnit",
                resolve: context => context.DbContext.Set<OrgUnit>());
            AddQueryConnectionField(
                name: "orgUnitConnection",
                resolve: context => context.DbContext.Set<OrgUnit>());

            AddQueryField(
                name: "roleType",
                resolve: context => context.DbContext.Set<RoleType>());
            AddQueryConnectionField(
                name: "roleTypeConnection",
                resolve: context => context.DbContext.Set<RoleType>());

            AddQueryField(
                name: "formTemplate",
                resolve: context => context.DbContext.Set<FormTemplate>());
            AddQueryConnectionField(
                name: "formTemplateConnection",
                resolve: context => context.DbContext.Set<FormTemplate>());

            AddQueryField(
                name: "formInstance",
                resolve: context => context.DbContext.Set<FormInstance>());
            AddQueryConnectionField(
                name: "formInstanceConnection",
                resolve: context => context.DbContext.Set<FormInstance>());

            AddQueryField(
                name: "fieldInstance",
                resolve: context => context.DbContext.Set<FieldInstance>());
            AddQueryConnectionField(
                name: "fieldInstanceConnection",
                resolve: context => context.DbContext.Set<FieldInstance>());

            AddQueryField(
                name: "workflowStageInstance",
                resolve: context => context.DbContext.Set<WorkflowStageInstance>());
            AddQueryConnectionField(
                name: "workflowStageInstanceConnection",
                resolve: context => context.DbContext.Set<WorkflowStageInstance>());

            AddQueryField(
                name: "workflowStageHistory",
                resolve: context => context.DbContext.Set<WorkflowStageHistory>());
            AddQueryConnectionField(
                name: "workflowStageHistoryConnection",
                resolve: context => context.DbContext.Set<WorkflowStageHistory>());

            AddQueryField(
                name: "workflowSubStageInistance",
                resolve: context => context.DbContext.Set<WorkflowSubStageInstance>());
            AddQueryConnectionField(
                name: "workflowSubStageInistanceConnection",
                resolve: context => context.DbContext.Set<WorkflowSubStageInstance>());

            #endregion
        }
    }
}