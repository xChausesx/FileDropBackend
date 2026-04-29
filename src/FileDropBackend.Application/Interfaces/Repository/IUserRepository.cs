using FileDropBackend.Domain.Models;

namespace FileDropBackend.Application.Interfaces.Repository;

public interface IUserRepository
{
	Task<List<User>> GetAllAsync();
	Task<User?> GetFirstAsync();
	Task AddAsync(User user);
	Task SaveChangesAsync();
}