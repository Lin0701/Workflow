namespace Workflow.Domain.Model
{
    public class Employee : Entity<int>
    {
        public string Cname { get; set; } = null!;
        public string EmployeeNo { get; set; } = null!;
        public string IDNumber { get; set; } = null!;
        public string CardCode { get; set; } = null!;
        public string Email { get; set; } = null!;
        public DateTime? Birthday { get; set; }
        public int SexId { get; set; }
        public int PauseDay { get; set; }

        public virtual IList<EmployeeCompany> EmployeeCompanies { get; set; } = null!;

        public virtual IList<EmployeeRole> EmployeeRoles { get; set; } = null!;

        public virtual IList<RoleType> RoleTypes { get; set; } = null!;

        public virtual IList<Employee> Reviewer { get; set; } = null!;

        public virtual IList<Employee> Agent { get; set; } = null!;

    }
}
