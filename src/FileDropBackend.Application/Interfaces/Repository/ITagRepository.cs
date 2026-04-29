using FileDropBackend.Domain.Models;

namespace FileDropBackend.Application.Interfaces.Repository;

public interface ITagRepository
{
	Task<List<Tag>> GetAllAsync();
}