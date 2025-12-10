using FileBox.Application.DTOs.Requests.Files;
using FileBox.Application.DTOs.Responses.Files;
using File = FileBox.Domain.Entities.File;

namespace FileBox.Application.Mappings;

public static class FileExtensions
{
    public static FileResponseDto ToDto(this File file)
    {
        return new FileResponseDto
        {
            Id = file.Id,
            Name = file.Name,
            Extension = file.Extension,
            FolderId = file.FolderId,
            CreatedAt = file.CreatedAt,
            ModifiedAt = file.ModifiedAt
        };
    }

    public static IEnumerable<FileResponseDto> ToDto(this IEnumerable<File> files)
    {
        return files.Select(x => x.ToDto());
    }

    public static List<FileResponseDto> ToDto(this List<File> files)
    {
        return files.Select(x => x.ToDto()).ToList();
    }
}