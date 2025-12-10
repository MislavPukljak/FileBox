namespace FileBox.Domain.Exceptions;

public class FolderNotFoundException : FileBoxException
{
    public FolderNotFoundException(Guid folderId)
        : base($"Folder with ID {folderId} not found", 404)
    {
    }
}
