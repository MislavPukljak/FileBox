using FileBox.Application.DTOs.Responses.Folders;
using FileBox.Domain.Entities;

namespace FileBox.Application.Mappings;

public static class FolderExtensions
{ 
    public static FolderResponseDto ToDto(this Folder folder)
    {
        return new FolderResponseDto
        {
            Id = folder.Id,
            Name = folder.Name,
            ParentFolderId = folder.ParentFolderId,
            CreatedAt = folder.CreatedAt,
            ModifiedAt = folder.ModifiedAt
        };
    }

    public static FolderDetailResponseDto ToDetailDto(this Folder folder)
    {
        return new FolderDetailResponseDto
        {
            Id = folder.Id,
            Name = folder.Name,
            ParentFolderId = folder.ParentFolderId,
            CreatedAt = folder.CreatedAt,
            ModifiedAt = folder.ModifiedAt,
            Files = folder.Files?.Select(x => x.ToDto()).ToList() ?? [],
            SubFolders = folder.SubFolders?.Select(x => x.ToDto()).ToList() ?? []
        };
    }

    public static IEnumerable<FolderResponseDto> ToDto(this IEnumerable<Folder> folders)
    {
        return folders.Select(x => x.ToDto());
    }

    public static List<FolderResponseDto> ToDto(this List<Folder> folders)
    {
        return folders.Select(x => x.ToDto()).ToList();
    }
}