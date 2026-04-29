namespace FileDropBackend.Domain.Models;
using System;

public class User
{
	public string Id { get; set; } = Guid.NewGuid().ToString();
	public string Username { get; set; } = string.Empty;
	public string Email { get; set; } = string.Empty;
	public string Role { get; set; } = string.Empty;
	public long QuotaBytes { get; set; }
	public long UsedBytes { get; set; }
	public DateTime CreatedAt { get; set; }
}
