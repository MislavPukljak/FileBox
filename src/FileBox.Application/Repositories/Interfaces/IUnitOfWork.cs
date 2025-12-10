namespace FileBox.Application.Repositories.Interfaces;

public interface IUnitOfWork
{
    IFileRepository Files { get; }
    IFolderRepository Folders { get; }
    Task<int> SaveChangesAsync();
}
