namespace FileDropBackend.Domain.Models;
public class FileMetadata
{
	public string Id { get; set; } = Guid.NewGuid().ToString();
	public string Name { get; set; } = string.Empty;
	public long Size { get; set; }
	public string MimeType { get; set; } = string.Empty;
	public string? FolderId { get; set; }
	public List<string> Tags { get; set; } = [];
	public DateTime CreatedAt { get; set; }
	public DateTime UpdatedAt { get; set; }
	public string CreatedBy { get; set; } = string.Empty;
	public int CurrentVersion { get; set; } = 1;
	public List<FileVersion> Versions { get; set; } = [];
}