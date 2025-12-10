using FileBox.Application.Common.Models;
using FileBox.Domain.Entities;
using FileBox.Infrastructure.Data.Context;
using FileBox.Application.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FileBox.Infrastructure.Repositories.Implementations;

public class FolderRepository : Repository<Folder>, IFolderRepository
{
    public FolderRepository(FileBoxDbContext context)
        : base(context)
    {
    }

    public async Task<Folder?> GetByIdWithDetailsAsync(Guid id)
    {
        return await _dbSet
            .Include(x => x.Files)
            .Include(x => x.SubFolders)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<Folder>> GetSubFoldersAsync(Guid parentId)
    {
        return await _dbSet
            .Where(x => x.ParentFolderId == parentId)
            .OrderBy(x => x.Name)
            .ToListAsync();
    }

    public async Task<PagedResult<Folder>> GetAllPagedAsync(int pageNumber, int pageSize)
    {
        var totalCount = await _dbSet.CountAsync();

        var items = await _dbSet
            .OrderBy(x => x.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var totalPages = (totalCount + pageSize - 1) / pageSize;
        return new PagedResult<Folder>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalPages =  totalPages
        };
    }

    public async Task<List<Folder>> SearchByExactNameAsync(string name, Guid? parentFolderId)
    {
        var query = _dbSet.AsQueryable();

        if (parentFolderId.HasValue)
        {
            query = query.Where(x => x.ParentFolderId == parentFolderId);
        }

        return await query
            .Where(x => x.Name == name)
            .ToListAsync();
    }

    public async Task<List<Folder>> GetTopStartingWithAsync(string prefix, Guid? parentFolderId, int top)
    {
        var query = _dbSet.AsQueryable();

        if (parentFolderId.HasValue)
        {
            query = query.Where(x => x.ParentFolderId == parentFolderId);
        }

        return await query
            .Where(x => x.Name.StartsWith(prefix))
            .OrderBy(x => x.Name)
            .Take(top)
            .ToListAsync();
    }

    public async Task<bool> FolderExistsAsync(Guid? parentFolderId, string name)
    {
        return await _dbSet
            .AnyAsync(x => x.ParentFolderId == parentFolderId && x.Name == name);
    }
}
