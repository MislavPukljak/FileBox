using Asp.Versioning;
using FileBox.Application.DTOs.Requests.Folders;
using FileBox.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FileBox.Api.Controllers.V1;

/// <summary>
/// Manages folder operations including hierarchical folder structure, CRUD, and search
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class FoldersController : ControllerBase
{
    private readonly IFolderService _folderService;

    /// <summary>
    /// Initializes a new instance of the <see cref="FoldersController"/> class
    /// </summary>
    /// <param name="folderService">The folder service for managing folder operations</param>
    public FoldersController(IFolderService folderService)
    {
        _folderService = folderService;
    }

    /// <summary>
    /// Creates a new folder or subfolder
    /// </summary>
    /// <param name="folderDto">Folder creation details (name, optional parentFolderId)</param>
    /// <returns>The created folder</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateFolderAsync([FromBody] CreateFolderRequestDto folderDto)
    {
        var result = await _folderService.CreateFolderAsync(folderDto);
        
        return CreatedAtAction(nameof(GetFolderById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Gets a folder by its unique identifier (basic info only)
    /// </summary>
    /// <param name="id">The folder ID</param>
    /// <returns>The folder details</returns>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetFolderById(Guid id)
    {
        var result = await _folderService.GetByIdAsync(id);
        
        return Ok(result);
    }
    
    /// <summary>
    /// Gets a folder with all its files and subfolders 
    /// </summary>
    /// <param name="id">The folder ID</param>
    /// <returns>The folder with detailed information including files and subfolders</returns>
    [HttpGet("{id:guid}/details")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetFolderWithDetailsAsync(Guid id)
    {
        var result = await _folderService.GetByIdWithDetailsAsync(id);
        
        return Ok(result);
    }

    /// <summary>
    /// Gets all folders with pagination
    /// </summary>
    /// <param name="pageNumber">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 10)</param>
    /// <returns>Paginated list of folders</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllFoldersAsync(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _folderService.GetAllPagedAsync(pageNumber, pageSize);
        
        return Ok(result);
    }

    /// <summary>
    /// Gets all subfolders within a parent folder
    /// </summary>
    /// <param name="parentId">The parent folder ID</param>
    /// <returns>List of subfolders</returns>
    [HttpGet("{parentId:guid}/subfolders")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSubFoldersAsync(Guid parentId)
    {
        var result = await _folderService.GetSubFolderAsync(parentId);
        
        return Ok(result);
    }

    /// <summary>
    /// Updates an existing folder's name
    /// </summary>
    /// <param name="id">The folder ID</param>
    /// <param name="folderDto">Updated folder details</param>
    /// <returns>The updated folder</returns>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateFolderAsync(
        Guid id,
        [FromBody] UpdateFolderRequestDto folderDto)
    {
        var result = await _folderService.UpdateAsync(id, folderDto);
        
        return Ok(result);
    }

    /// <summary>
    /// Deletes a folder and all its contents (cascade delete)
    /// </summary>
    /// <param name="id">The folder ID</param>
    /// <returns>No content</returns>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteFolderAsync(Guid id)
    {
        await _folderService.DeleteFolderRecursivelyAsync(id);
        
        return NoContent();
    }

    /// <summary>
    /// Searches for folders by exact name match
    /// </summary>
    /// <param name="name">Exact folder name to search for</param>
    /// <param name="parentFolderId">Optional parent folder ID to limit search scope</param>
    /// <returns>List of folders matching the exact name</returns>
    [HttpGet("search")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchByExactNameAsync(
        [FromQuery] string name,
        [FromQuery] Guid? parentFolderId = null)
    {
        var result = await _folderService.SearchByExactNameAsync(name, parentFolderId);
        
        return Ok(result);
    }

    /// <summary>
    /// Gets top 10 folders whose names start with the given prefix
    /// </summary>
    /// <param name="prefix">The prefix to search for</param>
    /// <param name="parentFolderId">Optional parent folder ID to limit search scope</param>
    /// <returns>Top 10 folders starting with the prefix</returns>
    [HttpGet("startingWith")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTopStartingWithAsync(
        [FromQuery] string prefix,
        [FromQuery] Guid? parentFolderId = null)
    {
        var result = await _folderService.GetTopStartingWithAsync(prefix, parentFolderId);
        
        return Ok(result);
    }
}