using Workflow.Application.Queries.GraphQL.Graphs;
using Workflow.Domain.Model;

namespace Workflow.Application.Queries.GraphQL
{
    public class Schema : global::GraphQL.Types.Schema
    {
        public Schema(IServiceProvider provider, Query query) :
            base(provider)
        {
            #region Identity

            RegisterTypeMapping(typeof(User), typeof(UserGraph));

            #endregion

            #region Personnel

            RegisterTypeMapping(typeof(Company), typeof(CompanyGraph));
            RegisterTypeMapping(typeof(Department), typeof(DepartmentGraph));
            RegisterTypeMapping(typeof(DepartmentParent), typeof(DepartmentParentGraph));
            RegisterTypeMapping(typeof(EmployeeCompany), typeof(EmployeeCompanyGraph));
            RegisterTypeMapping(typeof(Employee), typeof(EmployeeGraph));
            RegisterTypeMapping(typeof(EmployeePosition), typeof(EmployeePositionGraph));
            RegisterTypeMapping(typeof(EmployeePositionKind), typeof(EmployeePositionKindGraph));

            #endregion

            #region Workflow

            RegisterTypeMapping(typeof(SystemParameter), typeof(SystemParameterGraph));
            RegisterTypeMapping(typeof(FieldType), typeof(FieldTypeGraph));
            RegisterTypeMapping(typeof(AgentSetting), typeof(AgentSettingGraph));
            RegisterTypeMapping(typeof(OrgUnit), typeof(OrgUnitGraph));
            RegisterTypeMapping(typeof(RoleType), typeof(RoleTypeGraph));
            RegisterTypeMapping(typeof(FormTemplate), typeof(FormTemplateGraph));
            RegisterTypeMapping(typeof(FormInstance), typeof(FormInstanceGraph));
            RegisterTypeMapping(typeof(FieldInstance), typeof(FieldInstanceGraph));
            RegisterTypeMapping(typeof(WorkflowStageInstance), typeof(WorkflowStageInstanceGraph));
            RegisterTypeMapping(typeof(WorkflowStageHistory), typeof(WorkflowStageHistoryGraph));
            RegisterTypeMapping(typeof(WorkflowSubStageInstance), typeof(WorkflowSubStageInstanceGraph));
            #endregion

            Query = query;
        }
    }
}