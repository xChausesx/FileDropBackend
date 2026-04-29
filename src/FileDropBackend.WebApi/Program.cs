using FileDropBackend.Application.DependencyInjection;
using FileDropBackend.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

var ravenUrls = builder.Configuration.GetSection("RavenDB:Urls").Get<string[]>();
var databaseName = builder.Configuration.GetValue<string>("RavenDB:DatabaseName");

builder.Services.AddInfrastructure(ravenUrls!, databaseName!);
builder.Services.AddApplication();

builder.Services.AddCors(options =>
{
	options.AddPolicy("AllowReactApp", policy =>
	{
		policy.WithOrigins("http://localhost:3000")
			  .AllowAnyMethod()
			  .AllowAnyHeader();
	});
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseCors("AllowReactApp");
app.UseAuthorization();
app.MapControllers();

await app.RunAsync();