namespace FileBox.Application.DTOs.Responses.Files;

/// <summary>
/// Response DTO for file data
/// </summary>
public class FileResponseDto
{
    /// <summary>
    /// Unique identifier of the file
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Name of the file (without extension)
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// File extension (without the dot)
    /// </summary>
    public string Extension { get; set; } =  string.Empty;

    /// <summary>
    /// ID of the parent folder
    /// </summary>
    public Guid FolderId { get; set; }

    /// <summary>
    /// Date and time when the file was created 
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Date and time when the file was last modified
    /// </summary>
    public DateTime ModifiedAt { get; set; }
}