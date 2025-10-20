using System.ComponentModel.DataAnnotations;

namespace IdentityServer.Shared.Dtos;

public class AdminResetPasswordDto
{
    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    public string NewPassword { get; set; } = string.Empty;
}
