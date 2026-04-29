using FileDropBackend.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace FileDropBackend.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(IUserService userService) : ControllerBase
{
	[HttpGet]
	public async Task<IActionResult> GetUsers()
	{
		var users = await userService.GetUsersAsync();
		return Ok(users);
	}

	[HttpGet("me")]
	public async Task<IActionResult> GetCurrentUser()
	{
		var user = await userService.GetCurrentUserAsync();

		if (user == null)
		{
			return NotFound("No users found in database");
		}

		return Ok(user);
	}
}