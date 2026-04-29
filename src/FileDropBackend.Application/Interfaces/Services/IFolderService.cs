namespace FileDropBackend.Application.Interfaces.Services;
using FileDropBackend.Application.DTOs;
using FileDropBackend.Domain.Models;
using System.Collections.Generic;

public interface IFolderService
{
	Task<List<Folder>> GetAllFoldersAsync();
	Task<Folder> CreateFolderAsync(CreateFolderDto dto, string userId);
	Task<bool> DeleteFolderAsync(string id, string userId);
}