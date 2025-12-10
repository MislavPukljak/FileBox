namespace FileBox.Application.DTOs.Responses.Folders;

/// <summary>
/// Simple response DTO for folder data (without nested children)
/// </summary>
public class FolderResponseDto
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
}