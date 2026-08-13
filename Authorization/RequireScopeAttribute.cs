using Microsoft.AspNetCore.Authorization;

namespace DemoSalesPortal.Authorization;

/// <summary>
/// Authorization attribute that requires a specific scope from WSO2 token
/// Usage: [RequireScope("Product:Read")]
/// </summary>
public class RequireScopeAttribute : AuthorizeAttribute
{
    public const string PolicyPrefix = "Scope_";

    public RequireScopeAttribute(string scope)
    {
        Policy = $"{PolicyPrefix}{scope}";
    }
}
