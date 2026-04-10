namespace WebConsole.Models
{
    public class DropDownListModel
    {
        public dynamic Value { get; set; } = null!;
        public string Text { get; set; } = null!;
        public bool Disabled { get; set; }

        public DropDownListModel() { }

        public DropDownListModel(string value, string text, bool disabled) 
        {
            Value = value;
            Text = text;
            Disabled = disabled;
        }

        public DropDownListModel(int value, string text, bool disabled)
        {
            Value = value;
            Text = text;
            Disabled = disabled;
        }
    }
}
