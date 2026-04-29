using FileDropBackend.Application.DTOs;
using FileDropBackend.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace FileDropBackend.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FoldersController(IFolderService folderService) : ControllerBase
{
	private readonly IFolderService _folderService = folderService;

	[HttpGet]
	public async Task<IActionResult> GetFolders()
	{
		var folders = await _folderService.GetAllFoldersAsync();
		return Ok(folders);
	}

	[HttpPost]
	public async Task<IActionResult> CreateFolder([FromBody] CreateFolderDto dto, [FromQuery] string userId)
	{
		var folder = await _folderService.CreateFolderAsync(dto, userId);
		return Ok(folder);
	}

	[HttpDelete("{id}")]
	public async Task<IActionResult> DeleteFolder(string id, [FromQuery] string userId)
	{
		var success = await _folderService.DeleteFolderAsync(id, userId);

		if (!success) return NotFound();

		return NoContent();
	}
}