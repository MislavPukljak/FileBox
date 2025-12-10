using FileBox.Application.Common.Models;
using FileBox.Application.DTOs.Requests.Folders;
using FileBox.Application.DTOs.Responses.Folders;

namespace FileBox.Application.Services.Interfaces;

public interface IFolderService
{
    Task<FolderResponseDto> CreateFolderAsync(CreateFolderRequestDto requestDto);

    Task<FolderResponseDto> GetByIdAsync(Guid id);
    
    Task<FolderDetailResponseDto> GetByIdWithDetailsAsync(Guid id);
    
    Task<PagedResult<FolderResponseDto>> GetAllPagedAsync(int pageNumber, int pageSize);

    Task<IEnumerable<FolderResponseDto>> GetSubFolderAsync(Guid parentId);
    
    Task<IEnumerable<FolderResponseDto>> SearchByExactNameAsync(string name, Guid? parentFolderId = null);
    
    Task<IEnumerable<FolderResponseDto>> GetTopStartingWithAsync(string prefix, Guid? parentFolderId = null, int top = 10);
    
    Task<FolderResponseDto> UpdateAsync(Guid id, UpdateFolderRequestDto requestDto);
    
    Task DeleteFolderRecursivelyAsync(Guid id);
}