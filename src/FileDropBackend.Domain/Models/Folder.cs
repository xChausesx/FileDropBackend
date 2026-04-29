namespace FileDropBackend.Domain.Models;

public class Folder
{
	public string Id { get; set; } = Guid.NewGuid().ToString();
	public string Name { get; set; } = string.Empty;
	public string? ParentId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; } = string.Empty;
}