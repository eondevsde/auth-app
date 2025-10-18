using System.ComponentModel.DataAnnotations;

namespace IdentityServer.Shared.Dtos;

public class CreateUserDto
{
    [Required]
    public string? UserName { get; set; }

    [Required]
    [EmailAddress]
    public string? Email { get; set; }

    [Required]
    public string? Password { get; set; }

    public string? FullName { get; set; }
}
