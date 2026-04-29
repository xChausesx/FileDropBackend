using FileDropBackend.Application.Interfaces.Repository;
using FileDropBackend.Domain.Models;
using Raven.Client.Documents;
using Raven.Client.Documents.Session;

namespace FileDropBackend.Infrastructure.Repositories;

public class UserRepository(IAsyncDocumentSession session) : IUserRepository
{
	public async Task<List<User>> GetAllAsync()
	{
		return await session.Query<User>().ToListAsync();
	}

	public async Task<User?> GetFirstAsync()
	{
		return await session.Query<User>().FirstOrDefaultAsync();
	}

	public async Task AddAsync(User user)
	{
		await session.StoreAsync(user);
	}

	public async Task SaveChangesAsync()
	{
		await session.SaveChangesAsync();
	}
}