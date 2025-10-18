using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using IdentityServer.Shared.Dtos;

namespace IdentityAdminPortal;

public class RoleService
{
    private readonly HttpClient _httpClient;
    private readonly CustomAuthenticationStateProvider _authStateProvider;

    public RoleService(HttpClient httpClient, AuthenticationStateProvider authStateProvider)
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

    public async Task<PagedResult<RoleDto>?> GetRolesAsync(int page = 0, int pageSize = 10)
    {
        if (!await EnsureAuthHeader()) return null;
        try
        {
            return await _httpClient.GetFromJsonAsync<PagedResult<RoleDto>>($"api/management/roles?page={page}&pageSize={pageSize}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching roles: {ex.Message}");
            return null;
        }
    }

    public async Task<bool> CreateRoleAsync(CreateRoleDto role)
    {
        if (!await EnsureAuthHeader()) return false;
        var response = await _httpClient.PostAsJsonAsync("api/management/roles", role);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateRoleAsync(string oldRoleName, UpdateRoleDto dto)
    {
        if (!await EnsureAuthHeader()) return false;
        var response = await _httpClient.PutAsJsonAsync($"api/management/roles/{oldRoleName}", dto);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteRoleAsync(string roleName)
    {
        if (!await EnsureAuthHeader()) return false;
        var response = await _httpClient.DeleteAsync($"api/management/roles/{roleName}");
        return response.IsSuccessStatusCode;
    }
}
