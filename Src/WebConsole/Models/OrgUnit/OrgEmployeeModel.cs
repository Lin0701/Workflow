namespace WebConsole.Models
{
    public class OrgEmployeeModel
    {
        public string Id { get; set; } = null!;
        public string Cname { get; set; } = null!;
        public string EmployeeNo { get; set; } = null!;
        public string CardCode { get; set; } = null!;
        public List<string> RoleTypeIds { get; set; } = new List<string>();
    }
}
