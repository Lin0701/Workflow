using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace WebConsole.Authorization
{
    public static class SiteAuthorizationServiceExtensions
    {
        public static async Task<AuthorizationResult> AuthorizeAsync(this IAuthorizationService service, ClaimsPrincipal user, string permission, params string[] permissions)
        {
            var list = new List<string>(permissions);
            list.Add(permission);

            var requirement = new SiteRequirement(list);

            return await service.AuthorizeAsync(user, null, requirement);
        }
    }
}
