using DemoSalesPortal.Components;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.JsonWebTokens;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddHttpContextAccessor();
builder.Services.AddCascadingAuthenticationState();

// Add Role Permission Service
builder.Services.AddHttpClient<DemoSalesPortal.Services.RolePermissionService>();

// Load WSO2 settings for API calls
builder.Configuration.GetSection("WSO2").Get<Dictionary<string, string>>();

var wso2Settings = builder.Configuration.GetSection("WSO2");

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
});
//.AddOpenIdConnect(options =>
//{
//    var authority = wso2Settings["OidcAuthority"]?.TrimEnd('/')
//        ?? "https://localhost:9443/oauth2/oidcdiscovery";

//    options.Authority = authority;
//    options.MetadataAddress = authority + "/.well-known/openid-configuration";

//    options.ClientId = wso2Settings["ClientId"];
//    options.ClientSecret = wso2Settings["ClientSecret"];

//    options.ResponseType = "code";

//    options.CallbackPath = "/signin-oidc";
//    options.SignedOutCallbackPath = "/signout-callback-oidc";

//    options.SaveTokens = true;
//    options.GetClaimsFromUserInfoEndpoint = true;

//    options.MapInboundClaims = false;

//    options.TokenValidationParameters.NameClaimType = JwtRegisteredClaimNames.Name;
//    options.TokenValidationParameters.RoleClaimType = "groups";

//    options.Scope.Add("openid");
//    options.Scope.Add("profile");
//    options.Scope.Add("email");
//    options.Scope.Add("groups");
//    options.Scope.Add("roles");

//    options.RequireHttpsMetadata = false;

//    options.BackchannelHttpHandler = new HttpClientHandler
//    {
//        ServerCertificateCustomValidationCallback =
//            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
//    };

//    options.Events = new OpenIdConnectEvents
//    {
//        OnRedirectToIdentityProvider = context =>
//        {
//            context.ProtocolMessage.RedirectUri = wso2Settings["RedirectUri"];
//            return Task.CompletedTask;
//        }
//    };
//});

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