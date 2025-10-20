using IdentityServer.Shared.Dtos;
using IdentityServer.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Microsoft.Extensions.Logging;

namespace IdentityServerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class ManagementController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ILogger<ManagementController> _logger;

    public ManagementController(
        UserManager<ApplicationUser> userManager, 
        RoleManager<IdentityRole> roleManager,
        ILogger<ManagementController> logger)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _logger = logger;
    }

    [HttpPost("users")]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
    {
        var newUser = new ApplicationUser
        {
            UserName = dto.UserName,
            Email = dto.Email,
            FullName = dto.FullName
        };

        var result = await _userManager.CreateAsync(newUser, dto.Password);

        if (result.Succeeded)
        {
            return Ok(new { UserId = newUser.Id, Message = "User created successfully." });
        }

        foreach (var error in result.Errors)
        {
            _logger.LogWarning("IdentityError on user creation: Code={Code}, Description={Description}", error.Code, error.Description);
        }

        return BadRequest(result.Errors);
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] AdminResetPasswordDto dto)
    {
        var user = await _userManager.FindByIdAsync(dto.UserId);
        if (user == null)
        {
            return NotFound(new { Message = "User not found." });
        }

        // Remove the old password
        var removePasswordResult = await _userManager.RemovePasswordAsync(user);
        if (!removePasswordResult.Succeeded)
        {
            // This can happen if the user has an external login (Google, etc.) and no local password.
            // We can still try to add a new password.
            _logger.LogWarning($"Could not remove password for user {user.Id}, but proceeding to add new one.");
        }

        // Add the new password
        var addPasswordResult = await _userManager.AddPasswordAsync(user, dto.NewPassword);
        if (addPasswordResult.Succeeded)
        {
            return Ok(new { Message = "Password has been reset successfully." });
        }

        return BadRequest(addPasswordResult.Errors);
    }

    [HttpGet("users")]
    public async Task<IActionResult> GetUsers(
        [FromQuery] int page = 0, 
        [FromQuery] int pageSize = 10, 
        [FromQuery] string? sortBy = null, 
        [FromQuery] string? sortDirection = "asc",
        [FromQuery] string? search = null)
    {
        var query = _userManager.Users;

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(u => u.UserName.Contains(search) || u.Email.Contains(search) || u.FullName.Contains(search));
        }

        if (!string.IsNullOrEmpty(sortBy))
        {
            var parameter = Expression.Parameter(typeof(ApplicationUser), "u");
            var property = Expression.Property(parameter, sortBy);
            var lambda = Expression.Lambda(property, parameter);

            if (sortDirection?.ToLower() == "desc")
            {
                query = typeof(Queryable).GetMethods().Single(
                    method => method.Name == nameof(Queryable.OrderByDescending)
                        && method.IsGenericMethodDefinition
                        && method.GetGenericArguments().Length == 2
                        && method.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(ApplicationUser), property.Type)
                    .Invoke(null, new object[] { query, lambda }) as IOrderedQueryable<ApplicationUser>;
            }
            else
            {
                query = typeof(Queryable).GetMethods().Single(
                    method => method.Name == nameof(Queryable.OrderBy)
                        && method.IsGenericMethodDefinition
                        && method.GetGenericArguments().Length == 2
                        && method.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(ApplicationUser), property.Type)
                    .Invoke(null, new object[] { query, lambda }) as IOrderedQueryable<ApplicationUser>;
            }
        }

        var totalItems = await query.CountAsync();

        var users = await query
            .Skip(page * pageSize)
            .Take(pageSize)
            .Select(u => new UserDto { Id = u.Id, UserName = u.UserName, Email = u.Email, FullName = u.FullName })
            .ToListAsync();

        return Ok(new PagedResult<UserDto> { Items = users, TotalItems = totalItems });
    }


    [HttpGet("users/{id}")]
    public async Task<IActionResult> GetUser(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return NotFound(new { Message = "User not found." });
        }

        var roles = await _userManager.GetRolesAsync(user);

        return Ok(new { user.Id, user.UserName, user.Email, user.FullName, Roles = roles });
    }

    [HttpPut("users/{id}")]
    public async Task<IActionResult> UpdateUser(string id, [FromBody] UpdateUserDto dto)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return NotFound(new { Message = "User not found." });
        }

        user.FullName = dto.FullName;
        var updateResult = await _userManager.UpdateAsync(user);

        if (!updateResult.Succeeded)
        {
            return BadRequest(updateResult.Errors);
        }

        var currentRoles = await _userManager.GetRolesAsync(user);
        var rolesToRemove = currentRoles.Except(dto.Roles ?? new List<string>()).ToList();
        var rolesToAdd = (dto.Roles ?? new List<string>()).Except(currentRoles).ToList();

        if (rolesToRemove.Any())
        {
            var removeResult = await _userManager.RemoveFromRolesAsync(user, rolesToRemove);
            if (!removeResult.Succeeded)
            {
                return BadRequest(removeResult.Errors);
            }
        }

        if (rolesToAdd.Any())
        {
            var addResult = await _userManager.AddToRolesAsync(user, rolesToAdd);
            if (!addResult.Succeeded)
            {
                return BadRequest(addResult.Errors);
            }
        }

        return Ok(new { Message = "User updated successfully." });
    }

    [HttpDelete("users/{id}")]
    public async Task<IActionResult> DeleteUser(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return NotFound(new { Message = "User not found." });
        }

        var result = await _userManager.DeleteAsync(user);
        if (result.Succeeded)
        {
            return Ok(new { Message = "User deleted successfully." });
        }

        return BadRequest(result.Errors);
    }

    [HttpPost("assign-role")]
    public async Task<IActionResult> AssignRole([FromBody] AssignRoleDto assignRoleDto)
    {
        var user = await _userManager.FindByEmailAsync(assignRoleDto.Email);
        if (user == null)
        {
            return BadRequest(new { Message = "User not found." });
        }

        var roleExists = await _roleManager.RoleExistsAsync(assignRoleDto.RoleName);
        if (!roleExists)
        {
            return BadRequest(new { Message = "Role not found." });
        }

        var isInRole = await _userManager.IsInRoleAsync(user, assignRoleDto.RoleName);
        if (isInRole)
        {
            return BadRequest(new { Message = "User is already in this role." });
        }

        var result = await _userManager.AddToRoleAsync(user, assignRoleDto.RoleName);

        if (result.Succeeded)
        {
            return Ok(new { Message = $"User {user.Email} successfully assigned to role {assignRoleDto.RoleName}." });
        }

        return BadRequest(result.Errors);
    }

    // ******* CRUD for Roles *******

    [HttpPost("roles")]
    public async Task<IActionResult> CreateRole([FromBody] CreateRoleDto createRoleDto)
    {
        var roleExists = await _roleManager.RoleExistsAsync(createRoleDto.RoleName);
        if (roleExists)
        {
            return BadRequest(new { Message = "Role already exists." });
        }

        var result = await _roleManager.CreateAsync(new IdentityRole(createRoleDto.RoleName));
        if (result.Succeeded)
        {
            return Ok(new { Message = $"Role {createRoleDto.RoleName} created successfully." });
        }

        return BadRequest(result.Errors);
    }

    [HttpGet("roles")]
    public async Task<IActionResult> GetRoles(
        [FromQuery] int page = 0, 
        [FromQuery] int pageSize = 10, 
        [FromQuery] string? sortBy = null, 
        [FromQuery] string? sortDirection = "asc")
    {
        var query = _roleManager.Roles;

        if (!string.IsNullOrEmpty(sortBy))
        {
            var parameter = Expression.Parameter(typeof(IdentityRole), "r");
            var property = Expression.Property(parameter, sortBy);
            var lambda = Expression.Lambda(property, parameter);

            if (sortDirection?.ToLower() == "desc")
            {
                query = typeof(Queryable).GetMethods().Single(
                    method => method.Name == nameof(Queryable.OrderByDescending)
                        && method.IsGenericMethodDefinition
                        && method.GetGenericArguments().Length == 2
                        && method.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(IdentityRole), property.Type)
                    .Invoke(null, new object[] { query, lambda }) as IOrderedQueryable<IdentityRole>;
            }
            else
            {
                query = typeof(Queryable).GetMethods().Single(
                    method => method.Name == nameof(Queryable.OrderBy)
                        && method.IsGenericMethodDefinition
                        && method.GetGenericArguments().Length == 2
                        && method.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(IdentityRole), property.Type)
                    .Invoke(null, new object[] { query, lambda }) as IOrderedQueryable<IdentityRole>;
            }
        }

        var totalItems = await query.CountAsync();

        var roles = await query
            .Skip(page * pageSize)
            .Take(pageSize)
            .Select(r => new RoleDto { Id = r.Id, Name = r.Name })
            .ToListAsync();

        return Ok(new PagedResult<RoleDto> { Items = roles, TotalItems = totalItems });
    }

    [HttpPut("roles/{roleName}")]
    public async Task<IActionResult> UpdateRole(string roleName, [FromBody] UpdateRoleDto updateRoleDto)
    {
        var role = await _roleManager.FindByNameAsync(roleName);
        if (role == null)
        {
            return NotFound(new { Message = "Role not found." });
        }

        role.Name = updateRoleDto.NewRoleName;
        var result = await _roleManager.UpdateAsync(role);

        if (result.Succeeded)
        {
            return Ok(new { Message = $"Role {roleName} updated to {updateRoleDto.NewRoleName}." });
        }

        return BadRequest(result.Errors);
    }

    [HttpDelete("roles/{roleName}")]
    public async Task<IActionResult> DeleteRole(string roleName)
    {
        var role = await _roleManager.FindByNameAsync(roleName);
        if (role == null)
        {
            return NotFound(new { Message = "Role not found." });
        }

        var result = await _roleManager.DeleteAsync(role);

        if (result.Succeeded)
        {
            return Ok(new { Message = $"Role {roleName} deleted successfully." });
        }

        return BadRequest(result.Errors);
    }
}

