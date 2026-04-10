using Microsoft.AspNetCore.Authorization;

namespace WebConsole.Authorization
{
    public class SiteAuthorizeAttribute : AuthorizeAttribute
    {
        private const string POLICY_PREFIX = "SitePermission";

        public SiteAuthorizeAttribute(params string[] permissions)
        {
            if (permissions.Length != 0)
            {
                var s = string.Join(',', permissions);
                this.Policy = $"{POLICY_PREFIX}{s}";
            }
        }
    }
}