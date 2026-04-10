using MediatR;

namespace Workflow.Application.Commands
{
    public class UpdateWorkflowStageCommand : IRequest<bool>
    {
        public string UserId { get; set; } = null!;
        public string FormTemplateId { get; set; } = null!;
        public List<WorkflowBranchDTO> WorkflowBranchs { get; set; } = new List<WorkflowBranchDTO>();
    }

    public class WorkflowBranchDTO
    {
        public string BranchName { get; set; } = null!;
        public int BranchLevel { get; set; }
        public List<string> DepartmentIds { get; set; } = new List<string>();
        public List<string> PositionIds { get; set; } = new List<string>();
        public List<string> RoleTypeIds { get; set; } = new List<string>();
        public List<WorkflowStageDTO> WorkflowStages { get; set; } = new List<WorkflowStageDTO>();
    }

    public class WorkflowStageDTO
    {
        public string StageName { get; set; } = null!;
        public string StageType { get; set; } = null!;
        public int StageOrder { get; set; }
        public string ApprovalType { get; set; } = null!;
        public string TargetStageType { get; set; } = null!;
        public int? TargetStageOrder { get; set; }
        public List<WorkflowSubStageDTO> WorkflowSubStages { get; set; } = new List<WorkflowSubStageDTO>();
        
    }

    public class WorkflowSubStageDTO
    {
        public int ReviewLevel { get; set; }
        public string SubStageName { get; set; } = null!;
        public bool TeamPlusNotify { get; set; }
        public bool EmailNotify { get; set; }
        public int ActionNumber { get; set; }
        public ApproverDTO Approver { get; set; } = new ApproverDTO();
        public List<ApprovalRuleDTO> ApprovalRules { get; set; } = new List<ApprovalRuleDTO>();
        public List<FieldPermissionDTO> FieldPermissions { get; set; } = new List<FieldPermissionDTO>();
    }

    public class ApproverDTO
    {
        public int TreeLevel { get; set; }
        public string DepartmentType { get; set; } = null!;
        public string DepartmentId { get; set; } = null!;
        public List<string> PositionIds { get; set; } = null!;
        public List<string> RoleIds { get; set; } = null!;
        public List<string> EmployeeIds { get; set; } = null!;
    }

    public class ApprovalRuleDTO
    {
        public string FieldName { get; set; } = null!;
        public string Operator { get; set; } = null!;
        public string Value { get; set; } = null!;
        public string LogicalOperator { get; set; } = null!;
    }

    public class FieldPermissionDTO
    {
        public string FieldName { get; set; } = null!;
        public bool IsReadOnly { get; set; }
        public bool IsRequired { get; set; }
    }
}

