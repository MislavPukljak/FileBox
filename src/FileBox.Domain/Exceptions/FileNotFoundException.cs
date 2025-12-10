namespace FileBox.Domain.Exceptions;

public class FileNotFoundException : FileBoxException
{
    public FileNotFoundException(Guid fileId)
        : base($"File with ID {fileId} not found", 404)
    {
    }
}
