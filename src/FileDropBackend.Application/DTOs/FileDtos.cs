namespace FileDropBackend.Application.DTOs;

public record RenameDto(string Name);
public record MoveDto(string? FolderId);
public record TagDto(string Tag);
public record VersionDto(long Size, string Comment);
public record CreateFolderDto(string Name, string? ParentId);