using IdentityServer.Shared.Dtos;
using IdentityServer.Shared;
using IdentityServer.Data;
using IdentityServerApi.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Authorization;

namespace IdentityServerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtGeneratorService _jwtGeneratorService;
    private readonly IConfiguration _configuration;

    public AuthController(UserManager<ApplicationUser> userManager, IJwtGeneratorService jwtGeneratorService, IConfiguration configuration)
    {
        _userManager = userManager;
        _jwtGeneratorService = jwtGeneratorService;
        _configuration = configuration;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var user = new ApplicationUser { UserName = dto.Email, Email = dto.Email, FullName = dto.FirstName + " " + dto.LastName };
        var result = await _userManager.CreateAsync(user, dto.Password);

        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, "User"); // Assign default role
            return Ok(new { Message = "User registered successfully." });
        }

        return BadRequest(result.Errors);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
        {
            return Unauthorized(new { Message = "Invalid credentials." });
        }

        var roles = await _userManager.GetRolesAsync(user);
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Email, user.Email!),
            new Claim(ClaimTypes.Name, user.FullName!)
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        // Determine the audience based on the request
        string? audience = null;
        if (!string.IsNullOrEmpty(dto.Audience))
        {
            // If the client explicitly requested an audience, use it.
            // You might want to validate this audience against your configured audiences.
            audience = dto.Audience;
        }
        else
        {
            // Fallback to a default audience if none is specified (e.g., for the admin portal itself)
            audience = _configuration["JwtSettings:Audiences:app-portal-admin"];
        }

        if (string.IsNullOrEmpty(audience))
        {
            return BadRequest(new { Message = "Invalid or missing audience for token generation." });
        }

        var token = _jwtGeneratorService.GenerateToken(claims, audience);

        return Ok(new { Token = token });
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            // This should not happen if [Authorize] is working, but as a safeguard:
            return Unauthorized();
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return Unauthorized();
        }

        var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);

        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }

        return Ok(new { Message = "Password changed successfully." });
    }
}
