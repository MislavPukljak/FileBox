using FileBox.Application.Common.Models;
using FileBox.Domain.Entities;

namespace FileBox.Application.Repositories.Interfaces;

public interface IFolderRepository : IRepository<Folder>
{
    Task<Folder?> GetByIdWithDetailsAsync(Guid id);
    Task<List<Folder>> GetSubFoldersAsync(Guid parentId);
    Task<PagedResult<Folder>> GetAllPagedAsync(int pageNumber, int pageSize);
    Task<List<Folder>> SearchByExactNameAsync(string name, Guid? parentFolderId);
    Task<List<Folder>> GetTopStartingWithAsync(string prefix, Guid? parentFolderId, int top);
    Task<bool> FolderExistsAsync(Guid? parentFolderId, string name);
}
