namespace WebConsole.Models
{
    public class DocumentInfoModel
    {
        public string Id { get; set; } = null!;
        public string FileName { get; set; } = null!;
        public string ContentType { get; set; } = null!;
        public long FileSize { get; set; }
        public string CRDate { get; set; } = null!;
    }
}
