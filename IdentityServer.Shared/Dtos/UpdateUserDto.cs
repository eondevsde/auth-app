namespace IdentityServer.Shared.Dtos;

public class UpdateUserDto
{
    public string? FullName { get; set; }
    public List<string>? Roles { get; set; }
}
