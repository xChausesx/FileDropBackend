using FileDropBackend.Application.Interfaces.Repository;
using FileDropBackend.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Raven.Client.Documents;
using Raven.Client.Documents.Operations;
using Raven.Client.Exceptions.Database;
using Raven.Client.ServerWide;
using Raven.Client.ServerWide.Operations;

namespace FileDropBackend.Infrastructure.DependencyInjection;

public static class InfrastructureSetup
{
	public static IServiceCollection AddInfrastructure(this IServiceCollection services, string[] ravenUrls, string databaseName)
	{
		var store = new DocumentStore
		{
			Urls = ravenUrls,
			Database = databaseName
		};

		store.Initialize();
		EnsureDatabaseExists(store, databaseName);

		services.AddSingleton<IDocumentStore>(store);
		services.AddScoped(c => c.GetRequiredService<IDocumentStore>().OpenAsyncSession());
		services.AddScoped<IFileRepository, FileRepository>();
		services.AddScoped<IFolderRepository, FolderRepository>();
		services.AddScoped<IAuditRepository, AuditRepository>();
		services.AddScoped<ITagRepository, TagRepository>();
		services.AddScoped<IUserRepository, UserRepository>();

		return services;
	}

	private static void EnsureDatabaseExists(DocumentStore store, string databaseName)
	{
		int maxRetries = 10;
		for (int i = 0; i < maxRetries; i++)
		{
			try
			{
				store.Maintenance.ForDatabase(databaseName).Send(new GetStatisticsOperation());
				return;
			}
			catch (DatabaseDoesNotExistException)
			{
				store.Maintenance.Server.Send(new CreateDatabaseOperation(new DatabaseRecord(databaseName)));
				return;
			}
			catch
			{
				if (i == maxRetries - 1) throw;
				Console.WriteLine($"[RavenDB] Connecting... attempt {i + 1}/{maxRetries}");
				Thread.Sleep(3000);
			}
		}
	}
}