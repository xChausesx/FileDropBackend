namespace FileDropBackend.Application.DTOs;

using Microsoft.AspNetCore.Http;

public class FileUploadRequest
{
	public IFormFile File { get; set; } = null!;
	public string? FolderId { get; set; }
	public string? Tags { get; set; }
	public string UserId { get; set; } = string.Empty;
}