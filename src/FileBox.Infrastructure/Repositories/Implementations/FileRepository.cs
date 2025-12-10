using FileBox.Application.Common.Models;
using FileBox.Infrastructure.Data.Context;
using FileBox.Application.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using File = FileBox.Domain.Entities.File;

namespace FileBox.Infrastructure.Repositories.Implementations;

public class FileRepository : Repository<File>, IFileRepository
{
    public FileRepository(FileBoxDbContext context)
        : base(context)
    {
    }

    public async Task<List<File>> GetByFolderIdAsync(Guid folderId)
    {
        return await _dbSet
            .Where(x => x.FolderId == folderId)
            .Include(x => x.Folder)
            .ToListAsync();
    }

    public async Task<PagedResult<File>> GetByFolderIdPagedAsync(Guid folderId, int pageNumber, int pageSize)
    {
        var totalCount = await _dbSet.CountAsync(x => x.FolderId == folderId);

        var items = await _dbSet
            .Where(x => x.FolderId == folderId)
            .OrderBy(x => x.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Include(x => x.Folder)
            .ToListAsync();

        var totalPages = (totalCount + pageSize - 1) / pageSize;
        return new PagedResult<File>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalPages =  totalPages
        };
    }

    public async Task<PagedResult<File>> GetAllPagedAsync(int pageNumber, int pageSize)
    {
        var totalCount = await _dbSet.CountAsync();

        var items = await _dbSet
            .OrderBy(x => x.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Include(x => x.Folder)
            .ToListAsync();

        var totalPages = (totalCount + pageSize - 1) / pageSize;
        return new PagedResult<File>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalPages = totalPages
        };
    }

    public async Task<List<File>> SearchByExactNameAsync(string name, Guid? folderId)
    {
        var query = _dbSet.AsQueryable();

        if (folderId.HasValue)
        {
            query = query.Where(x => x.FolderId == folderId.Value);
        }

        return await query
            .Where(x => x.Name == name)
            .Include(x => x.Folder)
            .ToListAsync();
    }

    public async Task<List<File>> GetTopStartingWithAsync(string prefix, Guid? folderId, int top)
    {
        var query = _dbSet.AsQueryable();

        if (folderId.HasValue)
        {
            query = query.Where(x => x.FolderId == folderId.Value);
        }

        return await query
            .Where(x => x.Name.StartsWith(prefix))
            .OrderBy(x => x.Name)
            .Take(top)
            .Include(x => x.Folder)
            .ToListAsync();
    }

    public async Task<PagedResult<File>> GetByExtensionAsync(string extension, int pageNumber, int pageSize)
    {
        var totalCount = await _dbSet
            .CountAsync(x => x.Extension == extension);

        var items = await _dbSet
            .Where(x => x.Extension == extension)
            .OrderBy(x => x.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Include(x => x.Folder)
            .ToListAsync();

        var totalPages = (totalCount + pageSize - 1) / pageSize;
        return new PagedResult<File>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalPages = totalPages
        };
    }

    public async Task<bool> FileExistsInFolderAsync(Guid folderId, string name, string extension)
    {
        return await _dbSet
            .AnyAsync(x => x.FolderId == folderId && x.Name == name && x.Extension == extension);
    }
}
