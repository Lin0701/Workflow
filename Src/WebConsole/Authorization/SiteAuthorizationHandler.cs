using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace WebConsole.Authorization
{
    internal class SiteAuthorizationHandler : AuthorizationHandler<SiteRequirement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, SiteRequirement requirement)
        {
            var userPermissions = context.User.GetPermissions();

            if (requirement.Permissions.Intersect(userPermissions).Count() > 0)
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
