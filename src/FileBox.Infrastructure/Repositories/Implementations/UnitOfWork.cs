using FileBox.Infrastructure.Data.Context;
using FileBox.Application.Repositories.Interfaces;

namespace FileBox.Infrastructure.Repositories.Implementations;

public class UnitOfWork : IUnitOfWork
{
    private readonly FileBoxDbContext _context;
    private IFileRepository? _files;
    private IFolderRepository? _folders;
    private bool _disposed;

    public UnitOfWork(FileBoxDbContext context)
    {
        _context = context;
    }

    public IFileRepository Files => _files ??= new FileRepository(_context);
    public IFolderRepository Folders => _folders ??= new FolderRepository(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed && disposing)
        {
            _context.Dispose();
        }
        _disposed = true;
    }
}
