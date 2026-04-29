using FileDropBackend.Application.Interfaces.Services;
using FileDropBackend.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FileDropBackend.Application.DependencyInjection;

public static class ApplicationSetup
{
	public static IServiceCollection AddApplication(this IServiceCollection services)
	{
		services.AddScoped<IFileService, FileService>();
		services.AddScoped<IFolderService, FolderService>();
		services.AddScoped<IAuditService, AuditService>();
		services.AddScoped<ITagService, TagService>();
		services.AddScoped<IUserService, UserService>();

		return services;
	}
}