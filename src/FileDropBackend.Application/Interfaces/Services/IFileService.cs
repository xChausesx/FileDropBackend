namespace FileDropBackend.Application.Interfaces.Services;

using FileDropBackend.Application.DTOs;
using FileDropBackend.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IFileService
{
	Task<List<FileMetadata>> GetFilesAsync(string? folderId);
	Task<List<FileMetadata>> SearchFilesAsync(string? q, string? tag);
	Task<FileMetadata?> GetFileByIdAsync(string id);
	Task<FileMetadata> UploadFileAsync(string fileName, long size, string contentType, string? folderId, string? tags, string userId, Stream fileStream);
	Task<bool> DeleteFileAsync(string id, string userId);
	Task<FileMetadata?> RenameFileAsync(string id, string newName, string userId);
	Task<FileMetadata?> MoveFileAsync(string id, string? newFolderId, string userId);
	Task<FileMetadata?> AddTagAsync(string id, string tag, string userId);
	Task<FileMetadata?> RemoveTagAsync(string id, string tag, string userId);
	Task<FileMetadata?> CreateVersionAsync(string id, VersionDto dto, string userId);
}
