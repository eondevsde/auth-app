using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using IdentityServer.Shared.Dtos;
using Microsoft.Extensions.Configuration; // Add this using directive

namespace IdentityAdminPortal;

public class LoginResponse
{
    public string Token { get; set; }
}

public class AuthService
{
    private readonly HttpClient _httpClient;
    private readonly AuthenticationStateProvider _authenticationStateProvider;
    private readonly IConfiguration _configuration; // Declare IConfiguration

    public AuthService(HttpClient httpClient, AuthenticationStateProvider authenticationStateProvider, IConfiguration configuration) // Inject IConfiguration
    {
        _httpClient = httpClient;
        _authenticationStateProvider = authenticationStateProvider;
        _configuration = configuration; // Assign IConfiguration
    }

    public async Task<bool> LoginAsync(string email, string password)
    {
        var loginDto = new LoginDto
        {
            Email = email,
            Password = password,
// ClientId = "app-portal-admin"
            ClientId = _configuration["ClientId"]! // Get ClientId from configuration
        };
Console.WriteLine($"Using ClientId: {loginDto.ClientId}"); // Debug line to verify ClientId
        var response = await _httpClient.PostAsJsonAsync("api/auth/login", loginDto);

        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
            if (result?.Token != null)
            {
                await ((CustomAuthenticationStateProvider)_authenticationStateProvider).MarkUserAsAuthenticated(result.Token);
                return true;
            }
        }

        return false;
    }

    public async Task LogoutAsync()
    {
        await ((CustomAuthenticationStateProvider)_authenticationStateProvider).MarkUserAsLoggedOut();
    }
}
