namespace Workflow.Domain.Model
{
    public class FieldType : Entity<int>
    {
        public int? ParentId { get; private set; }

        public string Name { get; private set; } = null!;

        public string ComponentName { get; private set; } = null!;

        public string Icon { get; set; } = null!;

        public DateTime CRDate { get; private set; }

        public virtual User CRUser { get; private set; } = null!;

        public DateTime MDDate { get; private set; }

        public virtual User MDUser { get; private set; } = null!;

        public int Status { get; private set; }

        public FieldType() { }

        public FieldType
        (
            int id, int parentId, string name, string componentName, string icon, User crUser
        ) : base(id)
        { 
            var now = DateTime.Now;

            ParentId = parentId;
            Name = name;
            ComponentName = componentName;
            Icon = icon;
            CRDate = now;
            MDDate = now;
            CRUser = crUser;
            MDUser = crUser;
            Status = 1;
        }
    }
}
