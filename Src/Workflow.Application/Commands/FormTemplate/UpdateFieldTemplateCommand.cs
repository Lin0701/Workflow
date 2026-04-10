using MediatR;

namespace Workflow.Application.Commands
{
    public class UpdateFieldTemplateCommand : IRequest<bool>
    {
        public string UserId { get; set; } = null!;
        public string FormTemplateId { get; set; } = null!;
        public List<FieldGroupDTO> FieldGroups { get; set; } = new List<FieldGroupDTO>();

    }

    public class FieldTypeDTO
    {
        public string Id { get; set; } = null!;
        public string? ParentId { get; set; }
        public string Name { get; set; } = null!;
        public string ComponentName { get; set; } = null!;
        public string Icon { get; set; } = null!;
    }

    public class FieldGroupDTO
    {
        public string GroupName { get; set; } = null!;
        public int GroupType { get; set; }
        public int GroupSort { get; set; }
        public List<FieldTemplateDTO> FieldTemplates { get; set; } = new List<FieldTemplateDTO>();
    }

    public class FieldTemplateDTO
    {
        public string Label { get; set; } = "";
        public string Name { get; set; } = "";
        public string Value { get; set; } = "";
        public int Sort { get; set; }
        public int Row { get; set; }
        public int ColumnWidth { get; set; }
        public int? FieldWidth { get; set; }
        public string? DefaultValue { get; set; }
        public string? PlaceholderText { get; set; }
        public List<string> UploadTypes { get; set; } = new List<string>();
        public FieldTypeDTO FieldType { get; set; } = new FieldTypeDTO();
        public List<FieldTemplateOptionDTO> FieldOptions { get; set; } = new List<FieldTemplateOptionDTO>();
    }

    public class FieldTemplateOptionDTO
    {
        public string Key { get; set; } = null!;
        public string Value { get; set; } = null!;
    }
}

