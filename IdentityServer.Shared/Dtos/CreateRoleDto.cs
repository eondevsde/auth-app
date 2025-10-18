using System.ComponentModel.DataAnnotations;

namespace IdentityServer.Shared.Dtos;

public class CreateRoleDto
{
    [Required]
    public string RoleName { get; set; } = string.Empty;
}
