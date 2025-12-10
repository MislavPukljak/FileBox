namespace FileBox.Application.DTOs.Requests.Files;

/// <summary>
/// Request DTO for creating a new file
/// </summary>
public class CreateFileRequestDto
{
    /// <summary>
    /// Name of the file (without extension)
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// File extension (without the dot)
    /// </summary>
    public string Extension { get; set; } = string.Empty;
    
    /// <summary>
    /// ID of the parent folder
    /// </summary>
    public Guid FolderId { get; set; }
}
    
