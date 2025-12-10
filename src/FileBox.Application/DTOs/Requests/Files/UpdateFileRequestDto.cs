namespace FileBox.Application.DTOs.Requests.Files;

/// <summary>
/// Request DTO for updating an existing file
/// </summary>
public class UpdateFileRequestDto
{
    /// <summary>
    /// New name for the file (without extension)
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// New file extension (without the dot)
    /// </summary>
    public string Extension { get; set; } = string.Empty;

    /// <summary>
    /// ID of the new parent folder (can move file to different folder)
    /// </summary>
    public Guid FolderId { get; set; }
}