namespace FileDropBackend.Application.Interfaces.Repository;

using FileDropBackend.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public interface IFileRepository
{
	Task<List<FileMetadata>> GetFilesAsync(string? folderId);
	Task<List<FileMetadata>> SearchFilesAsync(string? q, string? tag);
	Task<FileMetadata?> GetByIdAsync(string id);
	Task AddAsync(FileMetadata file);
	void Delete(FileMetadata file);
	Task<Folder?> GetFolderByIdAsync(string id);
	Task<Tag?> GetTagByNameAsync(string name);
	Task<long> GetTotalSizeByUserAsync(string userId);
	Task AddTagAsync(Tag tag);
	void StoreAttachment(string fileId, string fileName, Stream stream, string contentType);
	Task SaveChangesAsync();
}
