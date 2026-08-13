using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace DemoSalesPortal.Authorization;

/// <summary>
/// Dynamic policy provider that creates policies for scope-based authorization
/// </summary>
public class ScopePolicyProvider : IAuthorizationPolicyProvider
{
    private const string ScopePrefix = RequireScopeAttribute.PolicyPrefix;
    private readonly DefaultAuthorizationPolicyProvider _fallbackPolicyProvider;

    public ScopePolicyProvider(IOptions<AuthorizationOptions> options)
    {
        _fallbackPolicyProvider = new DefaultAuthorizationPolicyProvider(options);
    }

    public Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (policyName.StartsWith(ScopePrefix, StringComparison.OrdinalIgnoreCase))
        {
            var scope = policyName.Substring(ScopePrefix.Length);
            var policy = new AuthorizationPolicyBuilder();
            policy.AddRequirements(new HasScopeRequirement(scope, "wso2"));
            return Task.FromResult<AuthorizationPolicy?>(policy.Build());
        }

        // Fall back to default policy provider
        return _fallbackPolicyProvider.GetPolicyAsync(policyName);
    }

    public Task<AuthorizationPolicy> GetDefaultPolicyAsync() =>
        _fallbackPolicyProvider.GetDefaultPolicyAsync();

    public Task<AuthorizationPolicy?> GetFallbackPolicyAsync() =>
        _fallbackPolicyProvider.GetFallbackPolicyAsync();
}
