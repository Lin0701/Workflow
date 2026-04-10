namespace WebConsole.Models
{
    public class AgentSettingModel
    {
        public string Id { get; set; } = null!;
        public string Reason { get; set; } = null!;
        public List<string> FormTemplateIds { get; set; } = new List<string>();
        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime EndDate { get; set; } = DateTime.Now;
        public string AgentId { get; set; } = null!;
        public string ApproverId { get; set; } = null!;
    }
}
