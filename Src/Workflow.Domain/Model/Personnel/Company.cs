namespace Workflow.Domain.Model
{
    public class Company : Entity<int>
    {
        public string CmpName { get; set; } = null!;
        public string CmpShort { get; set; } = null!;
    }
}
