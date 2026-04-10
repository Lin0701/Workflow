namespace WebConsole.Models
{
    public class FormTemplateModel
    {
        public string Id { get; set; } = null!;
        public string FormTemplateName { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string DepartmentId { get; set; } = null!;
        public string Version { get; set; } = null!;
        public int? Status { get; set; }

        public List<WorkflowBranchModel> WorkflowBranchs = new List<WorkflowBranchModel>();

        public List<FieldGroupModel> FieldGroups = new List<FieldGroupModel>();
    }
}
