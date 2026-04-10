namespace Workflow.Domain.Model
{
    public class TakeNo : Entity<int>
    {
        public string No { get; set; } = null!;

        public string Type { get; set; } = null!;

        public DateTime CRDate { get; set; }

        public virtual User CRUser { get; set; } = null!;

        public DateTime MDDate { get; set; }

        public virtual User MDUser { get; set; } = null!;

        public int Status { get; set; }

        public TakeNo() { }

        public TakeNo(string no, string type, User user)
        { 
            var nowTime = DateTime.Now;

            No = no;
            Type = type;
            CRDate = nowTime;
            CRUser = user;
            MDDate = nowTime;
            MDUser = user;
            Status = Status;
        }

        public void Set(string no, User user)
        {
            var nowTime = DateTime.Now;

            No = no;
            MDDate = nowTime;
            MDUser = user;
        }
    }
}
