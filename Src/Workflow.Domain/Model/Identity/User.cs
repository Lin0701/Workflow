namespace Workflow.Domain.Model
{
    public class User : Entity<int>
    {
        public string Account { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Email { get; set; } = null!;
        public virtual Employee? Employee { get; set; }
    }
}
