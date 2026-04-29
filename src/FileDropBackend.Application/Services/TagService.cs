using FileDropBackend.Application.Interfaces.Repository;
using FileDropBackend.Application.Interfaces.Services;
using FileDropBackend.Domain.Models;

namespace FileDropBackend.Application.Services;

public class TagService(ITagRepository repository) : ITagService
{
	public async Task<List<Tag>> GetAllTagsAsync()
	{
		return await repository.GetAllAsync();
	}
}