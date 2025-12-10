namespace FileBox.Domain.Exceptions;

public class FileBoxException : Exception
{
    public int StatusCode { get; }
    public FileBoxException(string message, int statusCode = 500)
       : base(message)
    {
        StatusCode = statusCode;
    }
}
