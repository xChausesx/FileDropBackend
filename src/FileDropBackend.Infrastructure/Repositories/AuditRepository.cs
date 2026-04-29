namespace FileDropBackend.Infrastructure.Repositories;
using FileDropBackend.Application.Interfaces.Repository;
using FileDropBackend.Domain.Models;
using Raven.Client.Documents;
using Raven.Client.Documents.Session;

public class AuditRepository(IAsyncDocumentSession session) : IAuditRepository
{
	private readonly IAsyncDocumentSession _session = session;

	public async Task<User?> GetUserByIdAsync(string userId)
	{
		return await _session.LoadAsync<User>(userId);
	}

	public async Task AddAsync(AuditEntry entry)
	{
		await _session.StoreAsync(entry);
	}

	public async Task<List<AuditEntry>> GetAllOrderedByTimestampDescAsync()
	{
		return await _session.Query<AuditEntry>()
							 .OrderByDescending(a => a.Timestamp)
							 .ToListAsync();
	}
}