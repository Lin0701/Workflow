namespace WebConsole.Models
{
    public class PanelBarModel
    {
        public string? Id { get; set; }

        public int? Type { get; set; }

        public string? Text { get; set; }

        public string? Parent { get; set; }

        public bool HasChildren { get; set; }

        public int Status { get; set; }
    }
}
