namespace Workflow.Domain.Model
{
    public class AgentSetting : Entity<long>
    {
        public virtual User Approver { get; private set; } = null!;

        public virtual User Agent { get; private set; } = null!;

        public DateTime StartDate { get; private set; }

        public DateTime EndDate { get; private set; }

        public string Reason { get; private set; } = null!;

        public string FormTemplateIdsJson { get; private set; } = null!;

        public virtual User CRUser { get; private set; } = null!;

        public DateTime CRDate { get; private set; }

        public virtual User MDUser { get; private set; } = null!;

        public DateTime MDDate { get; private set; }

        public int Status { get; private set; }

        public AgentSetting() { }

        public AgentSetting
        (
            long id, User approver, User agent, string reason, string formTemplateIdsJson, DateTime startDate, DateTime endDate, User crUser
        ) : base(id)
        {
            var now = DateTime.Now;

            Approver = approver;
            Agent = agent;
            Reason = reason;
            FormTemplateIdsJson = formTemplateIdsJson;
            StartDate = startDate;
            EndDate = endDate;
            CRUser = crUser;
            CRDate = now;
            MDUser = crUser;
            MDDate = now;
            Status = 1;
        }

        public void Delete(User user)
        { 
            Status = 0;
            MDDate = DateTime.Now;
            MDUser = user;
        }
    }
}
