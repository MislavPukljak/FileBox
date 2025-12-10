using FileBox.Application.DTOs.Responses.Files;

namespace FileBox.Application.DTOs.Responses.Folders;

/// <summary>
/// Detailed response DTO for folder data (includes nested subfolders and files)
/// </summary>
public class FolderDetailResponseDto
{
    /// <summary>
    /// Unique identifier of the folder
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Name of the folder 
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// ID of the parent folder. Null for root-level folders.
    /// </summary>
    public Guid? ParentFolderId { get; set; }

    /// <summary>
    /// Date and time when the folder was created
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Date and time when the folder was last modified
    /// </summary>
    public DateTime ModifiedAt { get; set; }

    /// <summary>
    /// List of direct subfolders (one level deep only)
    /// </summary>
    public List<FolderResponseDto> SubFolders { get; set; } = [];

    /// <summary>
    /// List of files in this folder
    /// </summary>
    public List<FileResponseDto> Files { get; set; } = [];
}