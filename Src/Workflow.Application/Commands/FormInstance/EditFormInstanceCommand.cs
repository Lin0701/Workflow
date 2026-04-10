using MediatR;

namespace Workflow.Application.Commands
{
    public class EditFormInstanceCommand : IRequest<bool>
    {
        public string FormInstanceId { get; set; } = null!;
        public string MDUserId { get; set; } = null!;
        public List<FieldInstanceDTO> FieldInstances { get; set; } = new List<FieldInstanceDTO>();
        public List<WorkflowStageInstanceDTO>? WorkflowStageInstances { get; set; } = null!;
    }

    public class FieldInstanceDTO
    {
        public string Id { get; set; } = null!;
        public string Label { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Value { get; set; } = null!;
        public FieldSettingsDTO FieldSetting { get; set; } = new FieldSettingsDTO();
    }

    public class FieldSettingsDTO
    {
        public string GroupName { get; set; } = null!;
        public int? GroupSort { get; set; }
        public int GroupType { get; set; }
        public int Sort { get; set; }
        public int Row { get; set; }
        public int? ColumnWidth { get; set; }
        public int? FieldWidth { get; set; }
        public bool IsRequired { get; set; }
        public string DefaultValue { get; set; } = null!;
        public string PlaceholderText { get; set; } = null!;
        public List<string> UploadTypes { get; set; } = new List<string>();
        public FieldTypeDTO FieldType { get; set; } = new FieldTypeDTO();

        public List<FieldTemplateOptionDTO> FieldOptions = new List<FieldTemplateOptionDTO>();
    }
}
