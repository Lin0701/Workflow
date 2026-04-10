namespace Workflow.Domain.Model
{
    public class EmployeePositionKind : Entity<int>
    {
        public string PositionKindName { get; set; } = null!;
        //public User CRUser { get; set; } = null!;
        //public DateTime CRDate { get; set; }
        //public User MDUser { get; set; } = null!;
        //public DateTime MDDate { get; set; }
    }
}
