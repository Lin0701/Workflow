using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace WebConsole.Authorization
{
    internal class SitePolicyProvider : IAuthorizationPolicyProvider
    {
        private const string POLICY_PREFIX = "SitePermission";
        public DefaultAuthorizationPolicyProvider FallbackPolicyProvider { get; }

        public SitePolicyProvider(IOptions<AuthorizationOptions> options)
        {
            FallbackPolicyProvider = new DefaultAuthorizationPolicyProvider(options);
        }

        public Task<AuthorizationPolicy> GetDefaultPolicyAsync() => FallbackPolicyProvider.GetDefaultPolicyAsync();

        public Task<AuthorizationPolicy> GetFallbackPolicyAsync() => FallbackPolicyProvider.GetFallbackPolicyAsync();

        public Task<AuthorizationPolicy> GetPolicyAsync(string policyName)
        {
            if (policyName.StartsWith(POLICY_PREFIX, StringComparison.OrdinalIgnoreCase))
            {
                var permissions = new List<string>();

                var s = policyName.Substring(POLICY_PREFIX.Length);
                foreach (var sp in s.Split(','))
                {
                    permissions.Add(sp);                    
                }

                var policy = new AuthorizationPolicyBuilder();
                policy.AddRequirements(new SiteRequirement(permissions));
                return Task.FromResult(policy.Build());
            }

            return FallbackPolicyProvider.GetPolicyAsync(policyName);
        }
    }
}
