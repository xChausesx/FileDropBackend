namespace FileDropBackend.Application.Interfaces.Repository;
using FileDropBackend.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IFolderRepository
{
	Task<List<Folder>> GetAllAsync();
	Task<Folder?> GetByIdAsync(string id);
	Task AddAsync(Folder folder);
	void Delete(Folder folder);
	Task<List<FileMetadata>> GetFilesInFolderAsync(string folderId);
	Task SaveChangesAsync();
}