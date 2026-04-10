using WebConsole.Infrastructure.Services.Workflow;

namespace WebConsole.Models
{
    public class FieldTemplateModel
    {
        public string Id { get; set; } = null!;
        public string Label { get; set; } = null!;
        public int Sort { get; set; }
        public int Row { get; set; }
        public string Name { get; set; } = null!;
        public string Value { get; set; } = null!;
        public int ColumnWidth { get; set; }
        public int? FieldWidth { get; set; }
        public string? DefaultValue { get; set; }
        public string? PlaceholderText { get; set; }
        public List<string> UploadTypes { get; set; } = new List<string>();
        public FieldTypeData FieldType { get; set; } = new FieldTypeData();
        public List<FieldOptionModel> FieldOptions { get; set; } = new List<FieldOptionModel>();

        //public List<FieldTemplateModel> TableFields = new List<FieldTemplateModel>();
    }

    public class FieldGroupModel
    {
        public string GroupName { get; set; } = null!;
        public int GroupType { get; set; }
        public int GroupSort { get; set; }
        public List<FieldTemplateModel> FieldTemplates { get; set; } = new List<FieldTemplateModel>();
    }

    public class FieldOptionModel
    {
        public string Id { get; set; } = null!;
        public string Key { get; set; } = null!;
        public string Value { get; set; } = null!;
    }
}
