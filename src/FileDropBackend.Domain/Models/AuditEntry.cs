namespace FileDropBackend.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class AuditEntry
{
	public string Id { get; set; } = Guid.NewGuid().ToString();
	public string UserId { get; set; } = string.Empty;
	public string Username { get; set; } = string.Empty;
	public string Action { get; set; } = string.Empty;
	public string TargetType { get; set; } = string.Empty;
	public string TargetId { get; set; } = string.Empty;
	public string TargetName { get; set; } = string.Empty;
	public string Details { get; set; } = string.Empty;
	public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
