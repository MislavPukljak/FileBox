namespace FileBox.Application.DTOs.Requests.Folders;

/// <summary>
/// Request DTO for updating an existing folder
/// </summary>
public class UpdateFolderRequestDto
{
    /// <summary>
    /// New name for the folder
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// ID of the new parent folder. Null to move to root level.
    /// </summary>
    public Guid? ParentFolderId { get; set; }
}