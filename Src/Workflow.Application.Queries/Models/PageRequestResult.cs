namespace Workflow.Application.Queries.Models
{
    public class PageRequestResult<T>
        where T : class
    {
        public int TotalCount { get; set; }
        public IEnumerable<T> Data { get; set; } = null!;
    }
}
