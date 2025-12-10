using FileBox.Infrastructure.Data.Context;
using FileBox.Application.Repositories.Interfaces;

namespace FileBox.Infrastructure.Repositories.Implementations;

public class UnitOfWork : IUnitOfWork
{
    private readonly FileBoxDbContext _context;
    private IFileRepository? _files;
    private IFolderRepository? _folders;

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
}
