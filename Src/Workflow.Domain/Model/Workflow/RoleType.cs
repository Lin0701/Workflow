namespace Workflow.Domain.Model
{
    public class RoleType : Entity<long>
    {
        public virtual IList<Employee> Employees { get; set; } = null!;

        public virtual IList<EmployeeRole> EmployeeRoles { get; set; } = null!;

        public string RoleName { get; set; } = null!;
    }
}
