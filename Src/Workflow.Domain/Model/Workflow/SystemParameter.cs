namespace Workflow.Domain.Model
{
    public class SystemParameter : Entity<long>
    {
        public string Type { get; private set; } = null!;

        public string? Value { get; private set; }

        public long? ParentId { get; private set; }

        public string Text { get; private set; } = null!;

        public DateTime CRDate { get; private set; }

        public virtual User CRUser { get; private set; } = null!;

        public DateTime MDDate { get; private set; }

        public virtual User MDUser { get; private set; } = null!;

        public int Status { get; private set; }

        public SystemParameter() { }

        public SystemParameter
        (
            string type,
            string? value,
            long? parentId,
            string text,
            User user
        )
        {
            var nowTime = DateTime.Now;

            Type = type; 
            Value = value; 
            ParentId = parentId;
            Text = text;
            CRUser = user;
            CRDate = nowTime;
            MDUser = user; 
            MDDate = nowTime;
            Status = 1;
        }
    }
}
