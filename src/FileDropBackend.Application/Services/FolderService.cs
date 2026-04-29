namespace FileDropBackend.Application.Services;

using FileDropBackend.Application.DTOs;
using FileDropBackend.Application.Interfaces.Repository;
using FileDropBackend.Application.Interfaces.Services;
using FileDropBackend.Domain.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class FolderService(IFolderRepository repository, IAuditService audit) : IFolderService
{
	private readonly IFolderRepository _repository = repository;
	private readonly IAuditService _audit = audit;

	public async Task<List<Folder>> GetAllFoldersAsync()
	{
		return await _repository.GetAllAsync();
	}

	public async Task<Folder> CreateFolderAsync(CreateFolderDto dto, string userId)
	{
		var folder = new Folder
		{
			Name = dto.Name,
			ParentId = string.IsNullOrEmpty(dto.ParentId) || dto.ParentId == "null" ? null : dto.ParentId,
			CreatedAt = DateTime.UtcNow,
			CreatedBy = string.IsNullOrEmpty(userId) ? "system" : userId
		};

		await _repository.AddAsync(folder);

		await _audit.LogActionAsync(folder.CreatedBy, "FOLDER_CREATE", "FOLDER", folder.Id, folder.Name, $"Created folder {folder.Name}");
		await _repository.SaveChangesAsync();

		return folder;
	}

	public async Task<bool> DeleteFolderAsync(string id, string userId)
	{
		var folder = await _repository.GetByIdAsync(id);
		if (folder == null) return false;

		var filesInFolder = await _repository.GetFilesInFolderAsync(id);
		foreach (var file in filesInFolder)
		{
			file.FolderId = null;
		}

		_repository.Delete(folder);

		await _audit.LogActionAsync(userId, "FOLDER_DELETE", "FOLDER", folder.Id, folder.Name, $"Deleted folder {folder.Name}");
		await _repository.SaveChangesAsync();

		return true;
	}
}