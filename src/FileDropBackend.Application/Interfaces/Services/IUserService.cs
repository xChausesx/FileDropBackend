namespace FileDropBackend.Application.Interfaces.Services;

using FileDropBackend.Domain.Models;

public interface IUserService
{
	Task<List<User>> GetUsersAsync();
	Task<User?> GetCurrentUserAsync();
}