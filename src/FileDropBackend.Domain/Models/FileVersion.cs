namespace FileDropBackend.Domain.Models;

public class FileVersion
{
	public string Id { get; set; } = Guid.NewGuid().ToString();
	public string FileId { get; set; } = string.Empty;
	public int VersionNumber { get; set; }
	public long Size { get; set; }
	public DateTime UploadedAt { get; set; }
	public string UploadedBy { get; set; } = string.Empty;
	public string Comment { get; set; } = string.Empty;
}