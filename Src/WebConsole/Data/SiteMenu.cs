namespace WebConsole.Data
{
    public class SiteMenu
    {
        public List<MenuItem> MenuItems { get; set; } = null!;
    }

    public class MenuItem
    {
        public string Title { get; set; } = null!;
        public string? Page { get; set; }
        public string? Icon { get; set; }
        public List<MenuItem>? SubItems { get; set; }
        public List<string>? Permissions { get; set; }
    }
}
