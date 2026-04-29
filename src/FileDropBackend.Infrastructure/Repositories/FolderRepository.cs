namespace FileDropBackend.Infrastructure.Repositories;

using FileDropBackend.Application.Interfaces.Repository;
using FileDropBackend.Domain.Models;
using Raven.Client.Documents;
using Raven.Client.Documents.Session;

public class FolderRepository(IAsyncDocumentSession session) : IFolderRepository
{
	private readonly IAsyncDocumentSession _session = session;

	public async Task<List<Folder>> GetAllAsync()
	{
		return await _session.Query<Folder>().ToListAsync();
	}

	public async Task<Folder?> GetByIdAsync(string id)
	{
		return await _session.LoadAsync<Folder>(id);
	}

	public async Task AddAsync(Folder folder)
	{
		await _session.StoreAsync(folder);
	}

	public void Delete(Folder folder)
	{
		_session.Delete(folder);
	}

	public async Task<List<FileMetadata>> GetFilesInFolderAsync(string folderId)
	{
		return await _session.Query<FileMetadata>().Where(f => f.FolderId == folderId).ToListAsync();
	}

	public async Task SaveChangesAsync()
	{
		await _session.SaveChangesAsync();
	}
}