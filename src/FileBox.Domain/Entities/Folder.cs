using FileBox.Domain.Constants;
using FileBox.Domain.Exceptions;

namespace FileBox.Domain.Entities;

public class Folder : BaseEntity
{
    private const int MaxNameLength = FileSystemConstants.MaxNameLength;
    
    public string Name { get; private set; } = string.Empty;
    
    public Guid? ParentFolderId { get; private set; }

    public Folder? ParentFolder { get; set; }

    public ICollection<Folder> SubFolders { get; set; } = [];
    
    public ICollection<File> Files { get; set; } = [];
    
    public static Folder Create(string name, Guid? parentFolderId)
    {
        ValidateName(name);

        return new Folder
        {
            Name = name.Trim(),
            ParentFolderId = parentFolderId == Guid.Empty ? null : parentFolderId
        };
    }

    public void Rename(string newName)
    {
        ValidateName(newName);
        
        Name = newName.Trim();
    }

    public void MoveTo(Guid? newParentFolderId)
    {
        if (newParentFolderId == Id)
        {
            throw new DomainException("Cannot move folder into itself.");
        }
        
        ParentFolderId = newParentFolderId ==  Guid.Empty ? null : newParentFolderId;
    }

    private static void ValidateName(string name)
    {
        var trimmedName = name.Trim();
        
        if (string.IsNullOrWhiteSpace(trimmedName))
        {
            throw new DomainException("Folder name cannot be empty.");
        }

        if (trimmedName.Length > MaxNameLength)
        {
            throw new DomainException($"Folder name cannot exceed {MaxNameLength} characters.");
        }

        if (trimmedName.IndexOfAny(FileSystemConstants.InvalidNameChars) >= 0)
        {
            throw new DomainException($"Folder name contains invalid characters. The following are not allowed: \\ / : * ? \" < > |");
        }
    }
}
