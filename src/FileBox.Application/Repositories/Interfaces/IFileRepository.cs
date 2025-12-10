using FileBox.Application.Common.Models;
using File = FileBox.Domain.Entities.File;

namespace FileBox.Application.Repositories.Interfaces;

public interface IFileRepository : IRepository<File>
{
    Task<List<File>> GetByFolderIdAsync(Guid folderId);
    Task<PagedResult<File>> GetByFolderIdPagedAsync(Guid folderId, int pageNumber, int pageSize);
    Task<PagedResult<File>> GetAllPagedAsync(int pageNumber, int pageSize);
    Task<List<File>> SearchByExactNameAsync(string name, Guid? folderId);
    Task<List<File>> GetTopStartingWithAsync(string prefix, Guid? folderId, int top);
    Task<PagedResult<File>> GetByExtensionAsync(string extension, int pageNumber, int pageSize);
    Task<bool> FileExistsInFolderAsync(Guid folderId, string name, string extension);
}
