using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace DemoSalesPortal.Authorization;

/// <summary>
/// Handles forbidden responses for scope-based authorization
/// Returns 403 with a JSON message for API calls
/// </summary>
public class ScopeForbiddenHandler : IAuthorizationHandler
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ScopeForbiddenHandler(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Task HandleAsync(AuthorizationHandlerContext context)
    {
        // Check if there are any pending requirements that haven't been met
        var pendingRequirements = context.PendingRequirements.ToList();

        if (pendingRequirements.Any())
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext != null && httpContext.Request.Path.StartsWithSegments("/api"))
            {
                // For API calls, return 403 JSON response
                httpContext.Response.StatusCode = 403;
                httpContext.Response.ContentType = "application/json";

                var response = new
                {
                    error = "Forbidden",
                    message = "You do not have the required scope to access this resource.",
                    requiredScope = pendingRequirements
                        .OfType<HasScopeRequirement>()
                        .FirstOrDefault()?.Scope
                };

                return httpContext.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
        }

        return Task.CompletedTask;
    }
}
