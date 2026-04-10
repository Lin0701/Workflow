namespace Workflow.Domain.Model
{
    public class FieldInstance : Entity<long>
    {
        public virtual FormInstance FormInstance { get; private set; } = null!;

        public string Label { get; private set; } = null!;

        public string Name { get; private set; } = null!;

        public string Value { get; private set; } = null!;

        public string FieldSettingJson { get; private set; } = null!;

        public FieldInstance() { }

        public FieldInstance
        (
            long id, string label, string name, string value, string fieldSettingJson
        ) : base(id) 
        { 
            Label = label;
            Name = name;
            Value = value;
            FieldSettingJson = fieldSettingJson;
        }

        public void SetValue(string value)
        {
            Value = value;
        }
    }
}
