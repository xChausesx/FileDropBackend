namespace FileDropBackend.Infrastructure.Repositories;
using FileDropBackend.Application.Interfaces.Repository;
using FileDropBackend.Domain.Models;
using Microsoft.AspNetCore.Http;
using Raven.Client.Documents;
using Raven.Client.Documents.Linq;
using Raven.Client.Documents.Session;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class FileRepository(IAsyncDocumentSession session) : IFileRepository
{
	public async Task<List<FileMetadata>> GetFilesAsync(string? folderId)
	{
		var query = session.Query<FileMetadata>();

		query = (!string.IsNullOrEmpty(folderId) && folderId != "null")
			? query.Where(f => f.FolderId == folderId)
			: query.Where(f => f.FolderId == null);

		return await query.OrderByDescending(f => f.CreatedAt).ToListAsync();
	}

	public async Task<List<FileMetadata>> SearchFilesAsync(string? q, string? tag)
	{
		var query = session.Query<FileMetadata>();
		if (!string.IsNullOrEmpty(tag)) query = query.Where(f => f.Tags.Contains(tag));

		var results = await query.ToListAsync();

		if (!string.IsNullOrEmpty(q))
		{
			var lowerQ = q.ToLower();
			results = [.. results
			.Where(f => f.Name.Contains(lowerQ, StringComparison.CurrentCultureIgnoreCase) ||
			f.Tags.Any(t => t.Contains(lowerQ, StringComparison.CurrentCultureIgnoreCase)))];
		}
		return results;
	}

	public async Task<long> GetTotalSizeByUserAsync(string userId)
	{
		var sizes = await session.Query<FileMetadata>()
				.Where(f => f.CreatedBy == userId)
				.Select(f => f.Size)
				.ToListAsync();

		return sizes.Sum();
	}

	public async Task<FileMetadata?> GetByIdAsync(string id) => await session.LoadAsync<FileMetadata>(id);

	public async Task AddAsync(FileMetadata file) => await session.StoreAsync(file);

	public void Delete(FileMetadata file) => session.Delete(file);

	public async Task<Folder?> GetFolderByIdAsync(string id) => await session.LoadAsync<Folder>(id);

	public async Task<Tag?> GetTagByNameAsync(string name) => await session.Query<Tag>().FirstOrDefaultAsync(t => t.Name == name);

	public async Task AddTagAsync(Tag tag) => await session.StoreAsync(tag);

	public void StoreAttachment(string fileId, string fileName, Stream stream, string contentType)
		=> session.Advanced.Attachments.Store(fileId, fileName, stream, contentType);

	public async Task SaveChangesAsync() => await session.SaveChangesAsync();
}