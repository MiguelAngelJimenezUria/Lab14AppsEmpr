using Lab10appsempr.Domain.Entities;
using Lab10_appsemprTicketera.Domain.Ports.IService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lab10_appsempr.Controller;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserRoleController : ControllerBase
{
    private readonly IUserRoleService _userRoleService;

    public UserRoleController(IUserRoleService userRoleService)
    {
        _userRoleService = userRoleService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userRoles = await _userRoleService.GetAllAsync();
        return Ok(userRoles);
    }

    [HttpGet("{userId:guid}/{roleId:guid}")]
    public async Task<IActionResult> GetByIds(Guid userId, Guid roleId)
    {
        var userRole = await _userRoleService.GetByIdsAsync(userId, roleId);
        return userRole is null ? NotFound() : Ok(userRole);
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<IActionResult> GetByUser(Guid userId)
    {
        var userRoles = await _userRoleService.GetByUserIdAsync(userId);
        return Ok(userRoles);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] UserRole userRole)
    {
        await _userRoleService.AddAsync(userRole);
        return CreatedAtAction(nameof(GetByIds), new { userId = userRole.UserId, roleId = userRole.RoleId }, userRole);
    }

    [HttpDelete("{userId:guid}/{roleId:guid}")]
    public async Task<IActionResult> Delete(Guid userId, Guid roleId)
    {
        await _userRoleService.DeleteAsync(userId, roleId);
        return NoContent();
    }
}

