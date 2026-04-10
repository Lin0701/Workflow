namespace Workflow.Domain.Model
{
    public class EmployeeRole
    {
        public virtual Employee Employee { get; set; } = null!;
        public virtual RoleType RoleType { get; set; } = null!;
    }
}
