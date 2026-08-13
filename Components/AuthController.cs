using DemoSalesPortal.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using System.Security.Claims;

namespace DemoSalesPortal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ScopeAuthorizationService _scopeService;

        public AuthController(ScopeAuthorizationService scopeService)
        {
            _scopeService = scopeService;
        }

        /// <summary>
        /// Get current user's scopes from token
        /// </summary>
        [HttpGet("scopes")]
        public IActionResult GetScopes()
        {
            var scopes = _scopeService.GetUserScopes();
            var accessToken = _scopeService.GetAccessToken();

            return Ok(new
            {
                Scopes = scopes,
                HasToken = !string.IsNullOrEmpty(accessToken)
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.AccessToken))
            {
                return BadRequest("Access token is required.");
            }

            // TODO: Replace this with proper WSO2 token validation
            var handler = new JsonWebTokenHandler();

            if (!handler.CanReadToken(request.AccessToken))
            {
                return Unauthorized("Invalid access token.");
            }

            var token = handler.ReadJsonWebToken(request.AccessToken);

            // Map ALL claims from the JWT token to see what WSO2 IS is sending
            var claims = new List<Claim>();

            // Add all claims from the token
            foreach (var claim in token.Claims)
            {
                claims.Add(new Claim(claim.Type, claim.Value));
            }

            // Store the raw access token so Blazor pages can retrieve it for API calls
            claims.Add(new Claim("access_token", request.AccessToken));

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            return Ok(new
            {
                Success = true
            });
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return Ok();
        }
    }

    public class LoginRequest
    {
        public string AccessToken { get; set; } = string.Empty;
    }
}