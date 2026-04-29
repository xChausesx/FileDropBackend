using FileDropBackend.Application.DTOs;
using FileDropBackend.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace FileDropBackend.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FilesController(IFileService fileService) : ControllerBase
{
	private readonly IFileService _fileService = fileService;

	[HttpGet]
	public async Task<IActionResult> GetFiles([FromQuery] string? folderId) =>
		Ok(await _fileService.GetFilesAsync(folderId));

	[HttpGet("search")]
	public async Task<IActionResult> SearchFiles([FromQuery] string? q, [FromQuery] string? tag) =>
		Ok(await _fileService.SearchFilesAsync(q, tag));

	[HttpGet("{id}")]
	public async Task<IActionResult> GetFileById(string id)
	{
		var file = await _fileService.GetFileByIdAsync(id);
		return file == null ? NotFound() : Ok(file);
	}

	[HttpPost]
	[Consumes("multipart/form-data")]
	public async Task<IActionResult> UploadFile([FromForm] FileUploadRequest request)
	{
		if (request.File == null || request.File.Length == 0)
			return BadRequest("File is empty.");

		using var ms = new MemoryStream();
		await request.File.CopyToAsync(ms);
		ms.Position = 0;

		var result = await _fileService.UploadFileAsync(
			request.File.FileName,
			request.File.Length,
			request.File.ContentType,
			request.FolderId,
			request.Tags,
			request.UserId,
			ms
		);

		return Ok(result);
	}

	[HttpDelete("{id}")]
	public async Task<IActionResult> DeleteFile(string id, [FromQuery] string userId)
	{
		var success = await _fileService.DeleteFileAsync(id, userId);
		return success ? NoContent() : NotFound();
	}

	[HttpPut("{id}/rename")]
	public async Task<IActionResult> RenameFile(string id, [FromBody] RenameDto dto, [FromQuery] string userId)
	{
		var result = await _fileService.RenameFileAsync(id, dto.Name, userId);
		return result == null ? NotFound() : Ok(result);
	}

	[HttpPut("{id}/move")]
	public async Task<IActionResult> MoveFile(string id, [FromBody] MoveDto dto, [FromQuery] string userId)
	{
		var result = await _fileService.MoveFileAsync(id, dto.FolderId, userId);
		return result == null ? NotFound() : Ok(result);
	}

	[HttpPost("{id}/tags")]
	public async Task<IActionResult> AddTagToFile(string id, [FromBody] TagDto dto, [FromQuery] string userId)
	{
		var result = await _fileService.AddTagAsync(id, dto.Tag, userId);
		return result == null ? NotFound() : Ok(result);
	}

	[HttpDelete("{id}/tags/{tag}")]
	public async Task<IActionResult> RemoveTagFromFile(string id, string tag, [FromQuery] string userId)
	{
		var result = await _fileService.RemoveTagAsync(id, tag, userId);
		return result == null ? NotFound() : Ok(result);
	}

	[HttpPost("{id}/versions")]
	public async Task<IActionResult> CreateFileVersion(string id, [FromBody] VersionDto dto, [FromQuery] string userId)
	{
		var result = await _fileService.CreateVersionAsync(id, dto, userId);
		return result == null ? NotFound() : Ok(result);
	}
}