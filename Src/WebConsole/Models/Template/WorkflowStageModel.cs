using System.ComponentModel.DataAnnotations;

namespace WebConsole.Models
{
    public class WorkflowBranchModel
    {
        [Required(ErrorMessage = "請填寫分支名稱")]
        public string BranchName { get; set; } = null!;

        [Required(ErrorMessage = "請填寫分支等級")]
        public int BranchLevel { get; set; }
        public List<string> DepartmentIds { get; set; } = new List<string>();
        public List<string> PositionIds { get; set; } = new List<string>();
        public List<string> RoleTypeIds { get; set; } = new List<string>();
        public List<WorkflowStageModel> WorkflowStages { get; set; } = new List<WorkflowStageModel>();
    }

    public class WorkflowStageModel : IValidatableObject
    {
        public string Id { get; set; } = null!;

        [Required(ErrorMessage = "請填寫關卡名稱")]
        public string StageName { get; set; } = null!;

        [Required(ErrorMessage = "請選擇關卡類型")]
        public string StageType { get; set; } = null!;

        [Required(ErrorMessage = "請填寫關卡代碼")]
        public int StageOrder { get; set; }

        [Required(ErrorMessage = "請選擇簽核類型")]
        public string ApprovalType { get; set; } = null!;

        [Required(ErrorMessage = "請選擇目標關卡類型")]
        public string TargetStageType { get; set; } = null!;

        public int? TargetStageOrder { get; set; }

        public List<WorkflowSubStageModel> WorkflowSubStages { get; set; } = new List<WorkflowSubStageModel>();

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (TargetStageType == "前往指定關卡")
            {
                if (!TargetStageOrder.HasValue)
                {
                    yield return new ValidationResult($"請填寫目標關卡代碼", new[] { nameof(TargetStageOrder) });
                }
            }

        }
    }

    public class WorkflowSubStageModel
    {
        public string Id { get; set; } = null!;
        public int ReviewLevel { get; set; }
        public string SubStageName { get; set; } = null!;
        public bool TeamPlusNotify { get; set; }
        public bool EmailNotify { get; set; }
        public int ActionNumber { get; set; }
        public ApproverModel Approver { get; set; } = new ApproverModel();
        public List<ApprovalRuleModel> ApprovalRules { get; set; } = new List<ApprovalRuleModel>();
        public List<FieldPermissionModel> FieldPermissions { get; set; } = new List<FieldPermissionModel>();

    }

    public class ApproverModel
    {
        public int TreeLevel { get; set; }
        public string DepartmentType { get; set; } = null!;
        public string DepartmentId { get; set; } = null!;
        public List<string> PositionIds { get; set; } = null!;
        public List<string> RoleIds { get; set; } = null!;
        public List<string> EmployeeIds { get; set; } = null!;
    }

    public class ApprovalRuleModel
    {
        public string FieldName { get; set; } = null!;
        public string Operator { get; set; } = null!;
        public string Value { get; set; } = null!;
        public string LogicalOperator { get; set; } = null!;
    }

    public class FieldPermissionModel
    {
        public string FieldName { get; set; } = null!;
        public bool IsReadOnly { get; set; }
        public bool IsRequired { get; set; }
    }
}
