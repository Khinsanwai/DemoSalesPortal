using Microsoft.AspNetCore.Authorization;

namespace DemoSalesPortal.Authorization;

/// <summary>
/// Authorization handler that validates scopes from WSO2 token
/// </summary>
public class HasScopeHandler : AuthorizationHandler<HasScopeRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        HasScopeRequirement requirement)
    {
        // If user is not authenticated, skip
        if (context.User?.Identity?.IsAuthenticated != true)
        {
            return Task.CompletedTask;
        }

        // Check for scope claims - WSO2 may use different claim types
        var scopeClaims = context.User.FindAll(c =>
            c.Type == "scope" ||
            c.Type == "scopes" ||
            c.Type == "scp" ||
            c.Type == "http://wso2.org/claims/scopes");

        var userScopes = new List<string>();
        foreach (var claim in scopeClaims)
        {
            // Scopes might be space-separated
            var scopes = claim.Value.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            userScopes.AddRange(scopes);
        }

        // Check if user has the required scope (case-insensitive)
        if (userScopes.Any(s => s.Equals(requirement.Scope, StringComparison.OrdinalIgnoreCase)))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
