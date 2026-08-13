using System.Security.Claims;

namespace DemoSalesPortal.Services;

/// <summary>
/// Service to check if the current user has required scopes from WSO2 token
/// </summary>
public class ScopeAuthorizationService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ScopeAuthorizationService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    /// <summary>
    /// Get all scopes from the current user's token
    /// </summary>
    public IEnumerable<string> GetUserScopes()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        if (user == null) return Enumerable.Empty<string>();

        // WSO2 scopes can be in different claim types depending on configuration
        // Try common claim types for scopes
        var scopeClaims = user.FindAll("scope")
            .Concat(user.FindAll("scopes"))
            .Concat(user.FindAll("scp"))
            .Concat(user.FindAll("http://wso2.org/claims/scopes"));

        var scopes = new List<string>();
        foreach (var claim in scopeClaims)
        {
            // Scopes might be space-separated or comma-separated
            var claimScopes = claim.Value.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
            scopes.AddRange(claimScopes);
        }

        // Also check for individual scope claims (each scope as separate claim)
        var individualScopes = user.FindAll(c =>
            c.Type.StartsWith("scope:") ||
            c.Type.StartsWith("http://wso2.org/claims/"))
            .Select(c => c.Value);

        scopes.AddRange(individualScopes);

        return scopes.Distinct().ToList();
    }

    /// <summary>
    /// Check if the current user has a specific scope
    /// </summary>
    public bool HasScope(string scope)
    {
        var userScopes = GetUserScopes();
        return userScopes.Any(s => s.Equals(scope, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Check if the current user has ANY of the required scopes
    /// </summary>
    public bool HasAnyScope(params string[] requiredScopes)
    {
        var userScopes = GetUserScopes();
        return requiredScopes.Any(required =>
            userScopes.Any(s => s.Equals(required, StringComparison.OrdinalIgnoreCase)));
    }

    /// <summary>
    /// Check if the current user has ALL of the required scopes
    /// </summary>
    public bool HasAllScopes(params string[] requiredScopes)
    {
        var userScopes = GetUserScopes();
        return requiredScopes.All(required =>
            userScopes.Any(s => s.Equals(required, StringComparison.OrdinalIgnoreCase)));
    }

    /// <summary>
    /// Get the access token from claims
    /// </summary>
    public string? GetAccessToken()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        return user?.FindFirst("access_token")?.Value;
    }
}
