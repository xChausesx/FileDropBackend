namespace FileDropBackend.Application.Interfaces.Repository;

using FileDropBackend.Domain.Models;
using System.Threading.Tasks;

public interface IAuditRepository
{
	Task<User?> GetUserByIdAsync(string userId);
	Task<List<AuditEntry>> GetAllOrderedByTimestampDescAsync();
	Task AddAsync(AuditEntry entry);
}