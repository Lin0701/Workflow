namespace Workflow.Application.Queries.QueryParameters
{
    public class FilterRequest : PageRequest
    {
        public string? DepartmentCode { get; set; }

        public string? FormNo { get; set; }

        public string? FormName { get; set; }

        public string? StartDate { get; set; }

        public string? EndDate { get; set; }
    }
}
