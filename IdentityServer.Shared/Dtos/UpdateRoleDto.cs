using System.ComponentModel.DataAnnotations;

namespace IdentityServer.Shared.Dtos;

public class UpdateRoleDto
{
    [Required]
    public string? NewRoleName { get; set; }
}
