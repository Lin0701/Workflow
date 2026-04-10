using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;

namespace WebConsole.Pages
{
    [AllowAnonymous]
    public class ForceLoginModel : PageModel
    {
        public async Task<IActionResult> OnGetAsync()
        {
            if (User.Identity?.IsAuthenticated ?? false)
            {
                await HttpContext.SignOutAsync("Cookies");
                await HttpContext.SignOutAsync("oidc");

                return new EmptyResult();
            }
            else
            {
                return RedirectToPage("~/");
            }
        }
    }
}
