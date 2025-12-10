namespace FileBox.Application.DTOs.Requests.Folders;

/// <summary>
/// Request DTO for creating a new folder
/// </summary>
public class CreateFolderRequestDto
{
    /// <summary>
    /// Name of the folder 
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// ID of the parent folder. Null for root-level folders.
    /// </summary>
    public Guid? ParentFolderId { get; set; }
}