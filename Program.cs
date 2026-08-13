using DemoSalesPortal.Authorization;
using DemoSalesPortal.Components;
using DemoSalesPortal.Data;
using DemoSalesPortal.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddHttpContextAccessor();
builder.Services.AddCascadingAuthenticationState();

// Add EF DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Services
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<ScopeAuthorizationService>();
builder.Services.AddHttpClient<RolePermissionService>();

// Load WSO2 settings for API calls
var wso2Settings = builder.Configuration.GetSection("WSO2");
var apiScopes = wso2Settings.GetSection("ApiResourceScopes").Get<string[]>() ?? Array.Empty<string>();

// Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    // None + Secure is required for cookies to work inside a cross-origin iframe.
    options.Cookie.SameSite = SameSiteMode.None;

    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    options.SlidingExpiration = true;
})
.AddOpenIdConnect(options =>
{
    var authority = wso2Settings["OidcAuthority"]?.TrimEnd('/')
        ?? "https://localhost:9443/oauth2/oidcdiscovery";

    options.Authority = authority;
    options.MetadataAddress = authority + "/.well-known/openid-configuration";

    options.ClientId = wso2Settings["ClientId"];
    options.ClientSecret = wso2Settings["ClientSecret"];

    options.ResponseType = "code";

    options.CallbackPath = "/signin-oidc";
    options.SignedOutCallbackPath = "/signout-callback-oidc";

    options.SaveTokens = true;
    options.GetClaimsFromUserInfoEndpoint = true;

    options.MapInboundClaims = false;

    options.TokenValidationParameters.NameClaimType = JwtRegisteredClaimNames.Name;
    options.TokenValidationParameters.RoleClaimType = "groups";

    // Standard OIDC scopes
    options.Scope.Add("openid");
    options.Scope.Add("profile");
    options.Scope.Add("email");
    options.Scope.Add("groups");
    options.Scope.Add("roles");

    // Add API Resource Scopes from appsettings.json
    foreach (var scope in apiScopes)
    {
        options.Scope.Add(scope);
    }

    options.RequireHttpsMetadata = false;

    options.BackchannelHttpHandler = new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback =
            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
    };

    options.Events = new OpenIdConnectEvents
    {
        OnRedirectToIdentityProvider = context =>
        {
            context.ProtocolMessage.RedirectUri = wso2Settings["RedirectUri"];
            return Task.CompletedTask;
        }
    };
});

// Authorization with scope-based policies
builder.Services.AddSingleton<IAuthorizationPolicyProvider, ScopePolicyProvider>();
builder.Services.AddScoped<IAuthorizationHandler, HasScopeHandler>();
builder.Services.AddScoped<IAuthorizationHandler, ScopeForbiddenHandler>();
builder.Services.AddAuthorization();
builder.Services.AddControllers();

var app = builder.Build();

// Configure pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();