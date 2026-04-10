namespace Workflow.Application.Queries.QueryParameters
{
    public class PageRequest
    {
        public int Offset { get; set; }
        public int PageSize { get; set; }
        public SortExpress[] Sorts { get; set; } = new SortExpress[0];
    }
}
