using FileDropBackend.Application.Interfaces.Repository;
using FileDropBackend.Domain.Models;
using Raven.Client.Documents;
using Raven.Client.Documents.Session;

namespace FileDropBackend.Infrastructure.Repositories;

public class TagRepository(IAsyncDocumentSession session) : ITagRepository
{
	public async Task<List<Tag>> GetAllAsync()
	{
		return await session.Query<Tag>().ToListAsync();
	}
}