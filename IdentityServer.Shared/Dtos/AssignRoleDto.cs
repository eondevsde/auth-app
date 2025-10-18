using System.ComponentModel.DataAnnotations;

namespace IdentityServer.Shared.Dtos;

public class AssignRoleDto
{
    public string? Email { get; set; }
    public string? RoleName { get; set; }
}
