using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Utilities.JWT
{
    public sealed class DynamicAuthorizationPolicyProvider : IAuthorizationPolicyProvider
    {
        private readonly DefaultAuthorizationPolicyProvider _fallback;
        private readonly ConcurrentDictionary<string, AuthorizationPolicy> _cache = new();

        public DynamicAuthorizationPolicyProvider(IOptions<AuthorizationOptions> options)
        {
            _fallback = new DefaultAuthorizationPolicyProvider(options);
        }

        public Task<AuthorizationPolicy> GetDefaultPolicyAsync()
            => _fallback.GetDefaultPolicyAsync();
        public Task<AuthorizationPolicy?> GetFallbackPolicyAsync() => _fallback.GetFallbackPolicyAsync();

        public Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
        {
            if (_cache.TryGetValue(policyName, out var cached))
                return Task.FromResult<AuthorizationPolicy?>(cached);

            // Build a dynamic policy: pass if user has exact OR prefixed permission
            var policy = new AuthorizationPolicyBuilder()
                .RequireAssertion(ctx =>
                {
                    var userPerms = ctx.User.Claims
                        .Where(c => c.Type == "permission")
                        .Select(c => c.Value)
                        .ToList();

                    return userPerms.Any(p =>
                        p.Equals(policyName, StringComparison.OrdinalIgnoreCase) ||
                        p.StartsWith(policyName + ".", StringComparison.OrdinalIgnoreCase));
                })
                .Build();

            _cache[policyName] = policy;
            return Task.FromResult<AuthorizationPolicy?>(policy);
        }
    }
}
