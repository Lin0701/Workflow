namespace WebConsole.Models
{
    public enum GroupType
    {
        Original = 1,
        Table = 2,
        file= 3
    }

    public class FormInstanceModel
    {
        public string Id { get; set; } = null!;
        public string FormNo { get; set; } = null!;
        public string FormName { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Version { get; set; } = null!;
        public int StageOrder { get; set; }
        public string DepartmentName { get; set; } = null!;
        public string Applicant { get; set; } = null!;
        public string CRDate { get; set; } = null!;
        public string CRUser { get; set; } = null!;
        public List<FieldInstanceModel> FieldInstances { get; set; } = new List<FieldInstanceModel>();
        public List<WorkflowStageInstanceModel> WorkflowStageInstances { get; set; } = new List<WorkflowStageInstanceModel>();
        public List<WorkflowStageHistoryModel> WorkflowStageHistorys { get; set; } = new List<WorkflowStageHistoryModel>();
    }

    public class FieldInstanceModel
    {
        public string Id { get; set; } = null!;
        public string Label { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Value { get; set; } = null!;
        public FieldSettingsModel FieldSetting { get; set; } = new FieldSettingsModel();
    }

    public class FieldSettingsModel
    {
        public string GroupName { get; set; } = null!;
        public int? GroupSort { get; set; }
        public GroupType GroupType { get; set; }
        public int Sort { get; set; }
        public int Row { get; set; }
        public int? ColumnWidth { get; set; }
        public int? FieldWidth { get; set; }
        public bool IsRequired { get; set; }
        public string DefaultValue { get; set; } = null!;
        public string PlaceholderText { get; set; } = null!;
        public string ParentName { get; set; } = null!;
        public bool IsTableChild { get; set; }
        public int Depth { get; set; }
        public FieldTypesModel FieldType { get; set; } = new FieldTypesModel();
        public List<FieldOptionModel> FieldOptions { get; set; } = new List<FieldOptionModel>();
        public List<string> UploadTypes { get; set; } = new List<string>();
    }

    public class FieldTypesModel
    {
        public string Id { get; set; } = null!;
        public string? ParentId { get; set; }
        public string ComponentName { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Icon { get; set; } = null!;
    }

    public class WorkflowStageInstanceModel
    {
        public string Id { get; set; } = null!;
        public string StageName { get; set; } = null!;
        public int StageOrder { get; set; }
        public string StageType { get; set; } = null!;
        public string ApprovalType { get; set; } = null!;
        public string TargetStageType { get; set; } = null!;
        public int TargetStageOrder { get; set; }
        public List<WorkflowSubStageInstanceModel> WorkflowSubStageInstances { get; set; } = new List<WorkflowSubStageInstanceModel>();
    }

    public class WorkflowSubStageInstanceModel
    {
        public string Id { get; set; } = null!;
        public string SubStageName { get; set; } = null!;
        public int ReviewLevel { get; set; }
        public int ReviewStatus { get; set; }
        public int ActionNumber { get; set; }
        public bool EmailNotify { get; set; }
        public bool TeamPlusNotify { get; set; }
        public List<ApproverInstanceModel> Approvers { get; set; } = new List<ApproverInstanceModel>();
        public List<ApprovalRuleModel> ApprovalRules { get; set; } = new List<ApprovalRuleModel>();
        public List<FieldPermissionModel> FieldPermissions { get; set; } = new List<FieldPermissionModel>();
    }

    public class WorkflowStageHistoryModel
    {
        public string StageName { get; set; } = null!;
        public string ActionName { get; set; } = null!;
        public string Comment { get; set; } = null!;
        public string CRDate { get; set; } = null!;
        public ApproverInstanceModel Approver { get; set; } = new ApproverInstanceModel();
    }

    public class ApproverInstanceModel
    { 
        public string DepartmentId { get; set; } = null!;
        public string DepartmentName { get; set; } = null!;
        public string EmployeeId { get; set; } = null!;
        public string EmployeeName { get; set; } = null!;
        public string PositionId { get; set; } = null!;
        public string PositionName { get; set; } = null!;

    }
}
