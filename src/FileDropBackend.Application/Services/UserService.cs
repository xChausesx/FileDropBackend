using FileDropBackend.Application.Interfaces.Repository;
using FileDropBackend.Application.Interfaces.Services;
using FileDropBackend.Domain.Models;

namespace FileDropBackend.Application.Services;

public class UserService(IUserRepository userRepository, IFileRepository fileRepository) : IUserService
{
	private readonly IUserRepository _userRepository = userRepository;
	private readonly IFileRepository _fileRepository = fileRepository;

	public async Task<List<User>> GetUsersAsync()
	{
		var users = await _userRepository.GetAllAsync();

		if (users.Count == 0)
		{
			var defaultUser = await CreateDefaultUserAsync();
			users.Add(defaultUser);
		}

		foreach (var user in users)
		{
			user.UsedBytes = await _fileRepository.GetTotalSizeByUserAsync(user.Id);
		}

		return users;
	}

	public async Task<User?> GetCurrentUserAsync()
	{
		var user = await _userRepository.GetFirstAsync();
		if (user != null)
		{
			user.UsedBytes = await _fileRepository.GetTotalSizeByUserAsync(user.Id);
		}
		return user;
	}

	private async Task<User> CreateDefaultUserAsync()
	{
		var defaultUser = new User
		{
			Id = "user-1",
			Username = "Admin User",
			Email = "admin@filedrop.local",
			Role = "admin",
			QuotaBytes = 10737418240,
			UsedBytes = 0,
			CreatedAt = DateTime.UtcNow
		};

		await _userRepository.AddAsync(defaultUser);
		await _userRepository.SaveChangesAsync();
		return defaultUser;
	}
}