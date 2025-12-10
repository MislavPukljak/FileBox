using FileBox.Domain.Entities;

namespace FileBox.Application.Repositories.Interfaces;

public interface IRepository<TEntity> where TEntity
    : BaseEntity
{
    Task<TEntity?> GetByIdAsync(Guid id);
    Task AddAsync(TEntity entity);
    void Update(TEntity entity);
    Task DeleteAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
}
