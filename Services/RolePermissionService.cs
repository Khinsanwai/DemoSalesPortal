using System.Net.Http.Headers;
using System.Text.Json;

namespace DemoSalesPortal.Services;

public class RolePermissionService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;
    private readonly ILogger<RolePermissionService> _logger;

    public RolePermissionService(HttpClient httpClient, IConfiguration config, ILogger<RolePermissionService> logger)
    {
        _httpClient = httpClient;
        _config = config;
        _logger = logger;
    }

    public async Task<List<RolePermission>> GetCurrentUserPermissionsAsync(string accessToken)
    {
        try
        {
            var apiUrl = _config["ShellManagementPortal:ApiUrl"] ?? "https://localhost:7203";
            var requestUrl = $"{apiUrl}/api/v1/rolepermission/GetByCurrentUser";

            var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var response = await _httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                _logger.LogInformation("Role permissions response: {Content}", content);

                var permissions = JsonSerializer.Deserialize<List<RolePermission>>(content,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                return permissions ?? new List<RolePermission>();
            }
            else
            {
                _logger.LogWarning("Failed to get role permissions. Status: {StatusCode}", response.StatusCode);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching role permissions");
        }

        return new List<RolePermission>();
    }
}

public class RolePermission
{
    public string RoleName { get; set; } = string.Empty;
    public string ScopeName { get; set; } = string.Empty;
    public string Display { get; set; } = string.Empty;
}
