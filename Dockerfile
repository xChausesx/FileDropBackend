FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/FileDropBackend.WebApi/FileDropBackend.WebApi.csproj", "FileDropBackend.WebApi/"]
COPY ["src/FileDropBackend.Application/FileDropBackend.Application.csproj", "FileDropBackend.Application/"]
COPY ["src/FileDropBackend.Domain/FileDropBackend.Domain.csproj", "FileDropBackend.Domain/"]
COPY ["src/FileDropBackend.Infrastructure/FileDropBackend.Infrastructure.csproj", "FileDropBackend.Infrastructure/"]

RUN dotnet restore "FileDropBackend.WebApi/FileDropBackend.WebApi.csproj"

COPY src/ .

WORKDIR "/src/FileDropBackend.WebApi"
RUN dotnet build "FileDropBackend.WebApi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "FileDropBackend.WebApi.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FileDropBackend.WebApi.dll"]