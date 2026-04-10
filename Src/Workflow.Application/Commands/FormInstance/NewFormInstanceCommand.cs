using MediatR;

namespace Workflow.Application.Commands
{
    public class NewFormInstanceCommand : IRequest<long>
    {
        public string FormTemplateId { get; set; } = null!;
        public string CRUserId { get; set; } = null!;
        public List<FieldGroupDTO> FieldGroups { get; set; } = new List<FieldGroupDTO>();
        public List<WorkflowStageInstanceDTO> WorkflowStageInstances { get; set; } = new List<WorkflowStageInstanceDTO>();
    }

    public class WorkflowStageInstanceDTO
    {
        public string Id { get; set; } = null!;
        public string StageName { get; set; } = null!;
        public string StageType { get; set; } = null!;
        public int StageOrder { get; set; }
        public string TargetStageType { get; set; } = null!;
        public string ApprovalType { get; set; } = null!;
        public int? TargetStageOrder { get; set; }
        public List<WorkflowStageSubInstanceDTO> WorkflowSubStageInstances { get; set; } = new List<WorkflowStageSubInstanceDTO>();
    }

    public class WorkflowStageSubInstanceDTO
    {
        public string Id { get; set; } = null!;
        public string SubStageName { get; set; } = null!;
        public int ReviewLevel { get; set; }
        public int ActionNumber { get; set; }
        public bool EmailNotify { get; set; }
        public bool TeamPlusNotify { get; set; }
        public List<ApproverInstanceDTO> Approvers { get; set; } = new List<ApproverInstanceDTO>();
        public List<ApprovalRuleDTO> ApprovalRules { get; set; } = new List<ApprovalRuleDTO>();
        public List<FieldPermissionDTO> FieldPermissions { get; set; } = new List<FieldPermissionDTO>();
    }

    public class ApproverInstanceDTO
    {
        public string EmployeeId { get; set; } = null!;
        public string EmployeeName { get; set; } = null!;
        public string DepartmentId { get; set; } = null!;
        public string DepartmentName { get; set; } = null!;
        public string PositionId { get; set; } = null!;
        public string PositionName { get; set; } = null!;
    }
}

