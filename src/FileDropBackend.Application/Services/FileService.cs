namespace FileDropBackend.Application.Services;
using FileDropBackend.Application.DTOs;
using FileDropBackend.Application.Interfaces.Repository;
using FileDropBackend.Application.Interfaces.Services;
using FileDropBackend.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class FileService(IFileRepository repository, IAuditService audit) : IFileService
{
	private readonly IFileRepository _repository = repository;
	private readonly IAuditService _audit = audit;

	public async Task<List<FileMetadata>> GetFilesAsync(string? folderId) => await _repository.GetFilesAsync(folderId);

	public async Task<List<FileMetadata>> SearchFilesAsync(string? q, string? tag) => await _repository.SearchFilesAsync(q, tag);

	public async Task<FileMetadata?> GetFileByIdAsync(string id) => await _repository.GetByIdAsync(id);

	public async Task<FileMetadata> UploadFileAsync(string fileName, long size, string contentType, string? folderId, string? tags, string userId, Stream fileStream)
	{
		var tagList = string.IsNullOrEmpty(tags) ? [] : tags.Split(',').Select(t => t.Trim()).ToList();
		var now = DateTime.UtcNow;
		var createdBy = string.IsNullOrEmpty(userId) ? "system" : userId;
		var finalFolderId = string.IsNullOrEmpty(folderId) || folderId == "null" ? null : folderId;

		var fileMeta = new FileMetadata
		{
			Name = fileName,
			Size = size,
			MimeType = contentType,
			FolderId = finalFolderId,
			Tags = tagList,
			CreatedBy = createdBy,
			CreatedAt = now,
			UpdatedAt = now
		};

		fileMeta.Versions.Add(new FileVersion
		{
			FileId = fileMeta.Id,
			VersionNumber = 1,
			Size = size,
			UploadedAt = now,
			UploadedBy = createdBy,
			Comment = "Initial upload"
		});

		await _repository.AddAsync(fileMeta);
		_repository.StoreAttachment(fileMeta.Id, fileName, fileStream, contentType);

		await _audit.LogActionAsync(createdBy, "UPLOAD", "FILE", fileMeta.Id, fileMeta.Name, $"Uploaded file {fileMeta.Name}");
		await _repository.SaveChangesAsync();

		return fileMeta;
	}

	public async Task<bool> DeleteFileAsync(string id, string userId)
	{
		var file = await _repository.GetByIdAsync(id);
		if (file == null) return false;

		_repository.Delete(file);
		await _audit.LogActionAsync(userId, "DELETE", "FILE", file.Id, file.Name, $"Deleted file {file.Name}");
		await _repository.SaveChangesAsync();
		return true;
	}

	public async Task<FileMetadata?> RenameFileAsync(string id, string newName, string userId)
	{
		var file = await _repository.GetByIdAsync(id);
		if (file == null) return null;

		var oldName = file.Name;
		file.Name = newName;
		file.UpdatedAt = DateTime.UtcNow;

		await _audit.LogActionAsync(userId, "RENAME", "FILE", file.Id, file.Name, $"Renamed from {oldName} to {newName}");
		await _repository.SaveChangesAsync();
		return file;
	}

	public async Task<FileMetadata?> MoveFileAsync(string id, string? newFolderId, string userId)
	{
		var file = await _repository.GetByIdAsync(id);
		if (file == null) return null;

		file.FolderId = newFolderId;
		file.UpdatedAt = DateTime.UtcNow;

		var folderName = "Root";
		if (!string.IsNullOrEmpty(newFolderId))
		{
			var folder = await _repository.GetFolderByIdAsync(newFolderId);
			if (folder != null) folderName = folder.Name;
		}

		await _audit.LogActionAsync(userId, "MOVE", "FILE", file.Id, file.Name, $"Moved to folder: {folderName}");
		await _repository.SaveChangesAsync();
		return file;
	}

	public async Task<FileMetadata?> AddTagAsync(string id, string tag, string userId)
	{
		var file = await _repository.GetByIdAsync(id);
		if (file == null) return null;

		if (!file.Tags.Contains(tag))
		{
			file.Tags.Add(tag);
			file.UpdatedAt = DateTime.UtcNow;

			var existingTag = await _repository.GetTagByNameAsync(tag);
			if (existingTag != null)
			{
				existingTag.FileCount++;
			}
			else
			{
				await _repository.AddTagAsync(new Tag { Name = tag, Color = $"#{new Random().Next(0x1000000):X6}", FileCount = 1 });
			}

			await _audit.LogActionAsync(userId, "TAG_ADD", "FILE", file.Id, file.Name, $"Added tag: {tag}");
			await _repository.SaveChangesAsync();
		}
		return file;
	}

	public async Task<FileMetadata?> RemoveTagAsync(string id, string tag, string userId)
	{
		var file = await _repository.GetByIdAsync(id);
		if (file == null) return null;

		file.Tags.Remove(tag);
		file.UpdatedAt = DateTime.UtcNow;

		var existingTag = await _repository.GetTagByNameAsync(tag);
		if (existingTag != null && existingTag.FileCount > 0)
		{
			existingTag.FileCount--;
		}

		await _audit.LogActionAsync(userId, "TAG_REMOVE", "FILE", file.Id, file.Name, $"Removed tag: {tag}");
		await _repository.SaveChangesAsync();
		return file;
	}

	public async Task<FileMetadata?> CreateVersionAsync(string id, VersionDto dto, string userId)
	{
		var file = await _repository.GetByIdAsync(id);
		if (file == null) return null;

		file.CurrentVersion++;
		file.Size = dto.Size;
		file.UpdatedAt = DateTime.UtcNow;

		file.Versions.Add(new FileVersion
		{
			FileId = file.Id,
			VersionNumber = file.CurrentVersion,
			Size = dto.Size,
			UploadedAt = DateTime.UtcNow,
			UploadedBy = userId,
			Comment = dto.Comment
		});

		await _audit.LogActionAsync(userId, "VERSION_CREATE", "FILE", file.Id, file.Name, $"Created version {file.CurrentVersion}: {dto.Comment}");
		await _repository.SaveChangesAsync();
		return file;
	}
}