namespace FileDropBackend.Application.Interfaces.Services;

using FileDropBackend.Domain.Models;

public interface IAuditService
{
	Task LogActionAsync(string userId, string action, string targetType, string targetId, string targetName, string details);

	Task<List<AuditEntry>> GetAuditLogsAsync();
}