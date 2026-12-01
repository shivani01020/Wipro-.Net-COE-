using EventManagement.Application.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Super Admin")]
public class UserManagementController : ControllerBase
{
    private readonly IUserManagementService _userManagementService;

    public UserManagementController(
        IUserManagementService userManagementService)
    {
        _userManagementService = userManagementService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _userManagementService.GetAllUsersAsync();
        return Ok(users);
    }

    [HttpPut("{userId}/role/{roleId}")]
    public async Task<IActionResult> UpdateRole(
        int userId,
        int roleId)
    {
        var result = await _userManagementService
            .UpdateUserRoleAsync(userId, roleId);

        if (!result)
        {
            return BadRequest(new
            {
                message = "User or role not found."
            });
        }

        return Ok(new
        {
            message = "User role updated successfully."
        });
    }
}