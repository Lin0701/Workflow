using Workflow.Domain.Model;

namespace Workflow.Domain.Model
{
    public class EmployeePosition : Entity<int>
    {
        public string PositionName { get; set; } = null!;
        public string Code { get; set; } = null!;
        public bool Boss { get; set; }
        public virtual EmployeePositionKind EmployeePositionKind { get; set; } = null!;
    }
}
