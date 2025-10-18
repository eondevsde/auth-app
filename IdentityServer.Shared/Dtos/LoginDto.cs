using System.ComponentModel.DataAnnotations;

namespace IdentityServer.Shared.Dtos;

public class LoginDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;

    public string ClientId { get; set; } = string.Empty;

    // Add this property
    public string? Audience { get; set; }
}
