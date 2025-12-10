using FileBox.Application.Common.Models;
using FileBox.Application.DTOs.Requests.Files;
using FileBox.Application.DTOs.Responses.Files;

namespace FileBox.Application.Services.Interfaces;

public interface IFileService
{
    Task<FileResponseDto> CreateFileAsync(CreateFileRequestDto requestDto);
    
    Task<FileResponseDto> GetByIdAsync(Guid id);

    Task<PagedResult<FileResponseDto>> GetAllPagedAsync(int pageNumber, int pageSize);
    
    Task<IEnumerable<FileResponseDto>> GetByFolderIdAsync(Guid folderId);
    
    Task<PagedResult<FileResponseDto>> GetByFolderIdPagedAsync(Guid folderId, int pageNumber, int pageSize);
    
    Task<IEnumerable<FileResponseDto>> SearchByExactNameAsync(string name, Guid? folderId = null);
    
    Task<IEnumerable<FileResponseDto>> GetTopStartingWithAsync(string prefix, Guid? folderId = null, int top = 10);
    
    Task<PagedResult<FileResponseDto>> GetByExtensionAsync(string extension, int pageNumber, int pageSize);

    Task<FileResponseDto> UpdateAsync(Guid id, UpdateFileRequestDto requestDto);
    
    Task DeleteAsync(Guid id);
}