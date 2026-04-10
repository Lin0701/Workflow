using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;

namespace WebConsole.Authorization
{
    internal class SiteRequirement : IAuthorizationRequirement
    {
        public IEnumerable<string> Permissions { get; private set; }

        public SiteRequirement(IEnumerable<string> permissions) 
        { 
            Permissions = permissions; 
        }
    }
}