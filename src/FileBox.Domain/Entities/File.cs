using FileBox.Domain.Constants;
using FileBox.Domain.Exceptions;

namespace FileBox.Domain.Entities;

public class File : BaseEntity
{
    private const int MaxNameLength = FileSystemConstants.MaxNameLength;
    public const int MaxExtensionLength = 20;
    
    public string Name { get; private set; } = string.Empty;
    
    public string Extension { get; private set; } = string.Empty;
    
    public Guid FolderId { get; private set; }

    public Folder Folder { get; set; } = null!;

    public static File Create(
        string name,
        string extension,
        Guid folderId)
    {
        ValidateName(name);
        ValidateExtension(extension);
        ValidateFolderId(folderId);

        return new File
        {
            Name = name.Trim(),
            Extension = NormalizeExtension(extension),
            FolderId = folderId
        };
    }

    public void Rename(string newName, string newExtension)
    {
        ValidateName(newName);
        ValidateExtension(newExtension);
        
        Name = newName.Trim();
        Extension = NormalizeExtension(newExtension);
    }

    public void MoveTo(Guid newFolderId)
    {
        ValidateFolderId(newFolderId);
        
        FolderId = newFolderId;
    }

    private static void ValidateName(string name)
    {
        var trimmedName = name.Trim();
        
        if (string.IsNullOrWhiteSpace(trimmedName))
        {
            throw new DomainException("File name cannot be empty.");
        }

        if (trimmedName.Length > MaxNameLength)
        {
            throw new DomainException($"File name cannot exceed {MaxNameLength} characters.");
        }

        if (trimmedName.IndexOfAny(FileSystemConstants.InvalidNameChars) >= 0)
        {
            throw new DomainException($"File name contains invalid characters. The following are not allowed: \\ / : * ? \" < > |");
        }
    }

    private static void ValidateExtension(string extension)
    {
        if (string.IsNullOrWhiteSpace(extension))
        {
            throw new DomainException("File extension cannot be empty.");
        }
        
        var normalized = NormalizeExtension(extension);

        if (normalized.Length > MaxExtensionLength)
        {
            throw new DomainException($"File extension cannot exceed {MaxExtensionLength} characters.");
        }
        
        if (!normalized.All(x => char.IsLetterOrDigit(x)))
        {
            throw new DomainException("Extension must contain only alphanumeric characters.");
        }
    }

    private static void ValidateFolderId(Guid folderId)
    {
        if (folderId == Guid.Empty)
        {
            throw new DomainException("File must be assigned to a valid folder.");
        }
    }

    private static string NormalizeExtension(string extension)
    {
        return extension.TrimStart('.').ToLowerInvariant();
    }
}
