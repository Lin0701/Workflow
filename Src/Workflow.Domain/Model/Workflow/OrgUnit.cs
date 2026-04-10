namespace Workflow.Domain.Model
{
    public class OrgUnit : Entity<int>
    {
        public virtual Department Department { get; set; } = null!;

        public int? DepartmentParentId { get; set; }

        public int? TiasLevel { get; set; }

        public string Icon { get; set; } = null!;

        public string Color { get; set; } = null!;

        public void UpdateLevel(int? level)
        {
            TiasLevel = level;
        }

        public void UpdateIcon(string icon, string color)
        { 
            Icon = icon;
            Color = color;
        }
    }
}
