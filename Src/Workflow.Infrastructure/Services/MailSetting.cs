namespace Workflow.Infrastructure.Services
{
    public class MailSetting
    {
        public const string SectionName = "Mail";
        public string SmtpHost { get; set; } = null!;
        public int SmtpPort { get; set; }
        public string MailFrom { get; set; } = null!;
        public string MailTo { get; set; } = null!;
        public string MailCC { get; set; } = null!;
        public string MailBcc { get; set; } = null!;
    }
}
