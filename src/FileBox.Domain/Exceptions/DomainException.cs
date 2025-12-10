namespace FileBox.Domain.Exceptions;

public class DomainException : FileBoxException
{
    public DomainException(string message) 
        : base(message, 400)
    {
    }
}