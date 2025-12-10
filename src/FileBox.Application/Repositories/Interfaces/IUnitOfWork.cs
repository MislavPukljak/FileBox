namespace FileBox.Application.Repositories.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IFileRepository Files { get; }
    IFolderRepository Folders { get; }
    Task<int> SaveChangesAsync();
}
