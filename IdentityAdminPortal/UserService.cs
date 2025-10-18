using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Web;
using IdentityServer.Shared.Dtos;

namespace IdentityAdminPortal;

public class UserService
{
    private readonly HttpClient _httpClient;
    private readonly CustomAuthenticationStateProvider _authStateProvider;

    public UserService(HttpClient httpClient, AuthenticationStateProvider authStateProvider)
    {
        _httpClient = httpClient;
        _authStateProvider = (CustomAuthenticationStateProvider)authStateProvider;
    }

    private async Task<bool> EnsureAuthHeader()
    {
        var token = await _authStateProvider.GetTokenAsync();
        if (string.IsNullOrEmpty(token)) return false;
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return true;
    }

    public async Task<bool> CreateUserAsync(CreateUserDto dto)
    {
        if (!await EnsureAuthHeader()) return false;
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/management/users", dto);
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine($"Error creating user: {e.Message}");
            return false;
        }
    }

    public async Task<PagedResult<UserDto>?> GetUsersAsync(string? searchString = null, int page = 0, int pageSize = 10, string? sortBy = null, string? sortDirection = "asc")
    {
        if (!await EnsureAuthHeader()) return null;
        
        var query = HttpUtility.ParseQueryString(string.Empty);
        query["page"] = page.ToString();
        query["pageSize"] = pageSize.ToString();
        if (!string.IsNullOrEmpty(searchString)) query["search"] = searchString;
        if (!string.IsNullOrEmpty(sortBy)) query["sortBy"] = sortBy;
        if (!string.IsNullOrEmpty(sortDirection)) query["sortDirection"] = sortDirection;

        var url = $"api/management/users?{query}";

        try
        {
            return await _httpClient.GetFromJsonAsync<PagedResult<UserDto>>(url);
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine($"Error fetching users: {e.Message}");
            return null;
        }
    }

    public async Task<UserDto?> GetUserAsync(string userId)
    {
        if (!await EnsureAuthHeader()) return null;
        try
        {
            return await _httpClient.GetFromJsonAsync<UserDto>($"api/management/users/{userId}");
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine($"Error fetching user: {e.Message}");
            return null;
        }
    }

    public async Task<bool> UpdateUserAsync(string userId, UpdateUserDto dto)
    {
        if (!await EnsureAuthHeader()) return false;
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"api/management/users/{userId}", dto);
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine($"Error updating user: {e.Message}");
            return false;
        }
    }

    public async Task<bool> DeleteUserAsync(string userId)
    {
        if (!await EnsureAuthHeader()) return false;
        try
        {
            var response = await _httpClient.DeleteAsync($"api/management/users/{userId}");
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine($"Error deleting user: {e.Message}");
            return false;
        }
    }
}
