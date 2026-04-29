using FileDropBackend.Application.Interfaces.Repository;
using FileDropBackend.Application.Interfaces.Services;
using FileDropBackend.Domain.Models;

namespace FileDropBackend.Application.Services;

public class AuditService(IAuditRepository repository) : IAuditService
{
	private readonly IAuditRepository _repository = repository;

	public async Task LogActionAsync(string userId, string action, string targetType, string targetId, string targetName, string details)
	{
		var user = await _repository.GetUserByIdAsync(userId) ?? new User { Username = "System" };

		var audit = new AuditEntry
		{
			UserId = userId,
			Username = user.Username,
			Action = action,
			TargetType = targetType,
			TargetId = targetId,
			TargetName = targetName,
			Details = details,
			Timestamp = DateTime.UtcNow
		};

		await _repository.AddAsync(audit);
	}

	public async Task<List<AuditEntry>> GetAuditLogsAsync()
	{
		return await _repository.GetAllOrderedByTimestampDescAsync();
	}
}