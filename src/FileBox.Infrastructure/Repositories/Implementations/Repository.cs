using FileBox.Domain.Entities;
using FileBox.Infrastructure.Data.Context;
using FileBox.Application.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FileBox.Infrastructure.Repositories.Implementations;

public class Repository<TEntity> : IRepository<TEntity>
    where TEntity : BaseEntity
{
    private readonly FileBoxDbContext _context;
    protected readonly DbSet<TEntity> _dbSet;

    public Repository(FileBoxDbContext context)
    {
        _context = context;
        _dbSet = context.Set<TEntity>();
    }

    public async Task<TEntity?> GetByIdAsync(Guid id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task AddAsync(TEntity entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public void Update(TEntity entity)
    {
        _dbSet.Update(entity);
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null)
        {
            _dbSet.Remove(entity);
        }
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        return await _dbSet.AnyAsync(x => x.Id == id);
    }
}
