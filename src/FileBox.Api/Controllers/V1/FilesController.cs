using Asp.Versioning;
using FileBox.Application.DTOs.Requests.Files;
using FileBox.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FileBox.Api.Controllers.V1;

/// <summary>
/// Manages file operations including create, read, update, delete, search, and filter
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class FilesController : ControllerBase
{
    private readonly IFileService _fileService;

    /// <summary>
    /// Initializes a new instance of the <see cref="FilesController"/> class
    /// </summary>
    /// <param name="fileService">The file service for managing file operations</param>
    public FilesController(IFileService fileService)
    {
        _fileService = fileService;
    }

    /// <summary>
    /// Creates new file in the specified folder
    /// </summary>
    /// <param name="fileDto">File creation details (name, extension, folderId</param>
    /// <returns>The created file</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateFile([FromBody] CreateFileRequestDto fileDto)
    {
        var result = await _fileService.CreateFileAsync(fileDto);
        
        return CreatedAtAction(nameof(GetFileById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Gets a file by its unique identifier
    /// </summary>
    /// <param name="id">The file ID</param>
    /// <returns>The file details</returns>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetFileById(Guid id)
    {
        var result = await _fileService.GetByIdAsync(id);
        
        return Ok(result);
    }

    /// <summary>
    /// Gets all files with pagination
    /// </summary>
    /// <param name="pageNumber">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 10)</param>
    /// <returns>Paginated list of files</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllFilesAsync(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _fileService.GetAllPagedAsync(pageNumber, pageSize);
         
        return Ok(result);
    }

    /// <summary>
    /// Gets all files in a specific folder
    /// </summary>
    /// <param name="folderId">The folder ID</param>
    /// <returns>List of files in the folder</returns>
    [HttpGet("folder/{folderId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFilesByFolderIdAsync(Guid folderId)
    {
        var result = await _fileService.GetByFolderIdAsync(folderId);
         
        return Ok(result);
    }
    /// <summary>
    /// Gets all files in a specific folder with pagination
    /// </summary>
    /// <param name="folderId">The folder ID</param>
    /// <param name="pageNumber">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 10)</param>
    /// <returns>Paginated list of files in the folder</returns>
    [HttpGet("folder/{folderId:guid}/paged")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFilesByFolderPagedAsync(
        Guid folderId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _fileService.GetByFolderIdPagedAsync(
            folderId,
            pageNumber,
            pageSize);
         
        return Ok(result);
    }

    /// <summary>
    /// Updates an existing file's name or extension
    /// </summary>
    /// <param name="id">The file ID</param>
    /// <param name="fileDto">Updated file details</param>
    /// <returns>The updated file</returns>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateFileAsync(Guid id, [FromBody] UpdateFileRequestDto fileDto)
    {
        var result = await _fileService.UpdateAsync(id, fileDto);
        
        return Ok(result);
    }


    /// <summary>
    /// Deletes a file permanently
    /// </summary>
    /// <param name="id">The file ID</param>
    /// <returns>No content</returns>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteFileAsync(Guid id)
    {
        await _fileService.DeleteAsync(id);
        
        return NoContent();
    }

    /// <summary>
    /// Searches for files by exact name match
    /// </summary>
    /// <param name="name">Exact file name to search for</param>
    /// <param name="folderId">Optional folder ID to limit search scope</param>
    /// <returns>List of files matching the exact name</returns>
    [HttpGet("search")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchByExactNameAsync(
        [FromQuery] string name,
        [FromQuery] Guid? folderId = null)
    {
        var result = await _fileService.SearchByExactNameAsync(name, folderId);
        
        return Ok(result);
    }

    /// <summary>
    /// Gets top 10 files whose names start with the given prefix
    /// </summary>
    /// <param name="prefix">The prefix to search for</param>
    /// <param name="folderId">Optional folder ID to limit search scope</param>
    /// <returns>Top 10 files starting with the prefix</returns>
    [HttpGet("startingWith")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTopStartingWithAsync(
        [FromQuery] string prefix,
        [FromQuery] Guid? folderId = null)
    {
        var result = await _fileService.GetTopStartingWithAsync(prefix, folderId);
        
        return Ok(result);
    }

    /// <summary>
    /// Filters files by extension with pagination
    /// </summary>
    /// <param name="extension">File extension (e.g., "pdf", "jpg")</param>
    /// <param name="pageNumber">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 10)</param>
    /// <returns>List of files with the specified extension</returns>
    [HttpGet("filter/extension")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> FilterByExtensionAsync(
        [FromQuery] string extension,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _fileService.GetByExtensionAsync(extension, pageNumber, pageSize);
        
        return Ok(result);
    }
}