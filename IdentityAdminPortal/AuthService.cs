using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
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
            ClientId = _configuration["ClientId"]! // Get ClientId from configuration
        };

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

    private class IdentityError
    {
        public string Description { get; set; } = string.Empty;
    }

    public async Task<(bool Success, string? ErrorMessage)> ChangePasswordAsync(ChangePasswordDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/auth/change-password", dto);

        if (response.IsSuccessStatusCode)
        {
            return (true, null);
        }

        var errorContent = await response.Content.ReadAsStringAsync();
        try
        {
            var errorList = JsonSerializer.Deserialize<List<IdentityError>>(errorContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return (false, errorList?.FirstOrDefault()?.Description ?? "An unknown error occurred.");
        }
        catch (JsonException)
        {
            // If the error response is not a JSON array of IdentityError, return the raw content.
            return (false, errorContent);
        }
    }
}
