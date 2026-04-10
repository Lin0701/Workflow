namespace Workflow.Domain.Model
{
    public class Department : Entity<int>
    {
        public string DepartmentCode { get; set; } = null!;
        public string DepartmentName { get; set; } = null!;
        public string DepartmentNo { get; set; } = null!;
        public virtual DepartmentParent? DepartmentParent { get; set; }
        public virtual OrgUnit? OrgUnit { get; set; }
        public int Status { get; set; }
        public virtual IList<EmployeeCompany> EmployeeCompanys { get; set; } = null!;
    }
}
