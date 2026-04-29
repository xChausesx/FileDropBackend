using FileDropBackend.Domain.Models;

namespace FileDropBackend.Application.Interfaces.Services;

public interface ITagService
{
	Task<List<Tag>> GetAllTagsAsync();
}