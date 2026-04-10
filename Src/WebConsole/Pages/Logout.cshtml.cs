using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebConsole.Pages
{
    public class LogoutSetting
    {
        public const string Position = "Logout";

        public string RedirectUri { get; set; } = null!;
    }

    public class LogoutModel : PageModel
    {
        private IConfiguration _configuration;

        public LogoutModel(IConfiguration configuration) 
        { 
            this._configuration = configuration;
        }

        public async Task OnGetAsync()
        {
            var logoutSetting = default(LogoutSetting);
            var logoutSection = this._configuration.GetSection(LogoutSetting.Position);
            if (logoutSection.Exists())
            {
                logoutSetting = logoutSection.Get<LogoutSetting>();
            }

            await HttpContext.SignOutAsync("Cookies");
            if (logoutSetting != null && !string.IsNullOrWhiteSpace(logoutSetting.RedirectUri)) 
            {
                await HttpContext.SignOutAsync("oidc", new AuthenticationProperties
                {
                    RedirectUri = logoutSetting.RedirectUri
                });
            }
            else
            {
                await HttpContext.SignOutAsync("oidc");
            }                
        }
    }
}
