namespace Workflow.Infrastructure.Services
{
    public class TeamPlusSetting
    {
        public const string SectionName = "TeamPlus";
        public int Channel { get; set; }
        public string WebapiBaseUrl { get; set; } = null!;
    }
}
