namespace Workflow.Domain.Model
{
    public class EmployeeCompany : Entity<int>
    {
        public int Active { get; set; }
        public int StatusId { get; set; }

        public DateTime TakeOffice { get; set; }

        public DateTime? LeaveOffice { get; set; }

        public DateTime? Pause1 { get; set; }
        public DateTime? Resume1 { get; set; }
        public DateTime? Pause2 { get; set; }
        public DateTime? Resume2 { get; set; }

        public virtual Employee Employee { get; set; } = null!;
        public virtual Company Company { get; set; } = null!;
        public virtual Department Department { get; set; } = null!;
        public virtual EmployeePosition EmployeePosition { get; set; } = null!;
    }
}
