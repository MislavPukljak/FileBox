using FileBox.Domain.Constants;

namespace FileBox.Application.Validators.Common;

public static class ValidNameAndExtension
{
    public static bool BeValidName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return false;
        }

        return !name.Any(c => FileSystemConstants.InvalidNameChars.Contains(c));
    }

    public static bool BeValidExtension(string extension)
    {
        if (string.IsNullOrWhiteSpace(extension))
        {
            return false;
        }

        if (extension.StartsWith('.'))
        {
            extension = extension.TrimStart('.');
        }

        return extension.All(c => char.IsLetterOrDigit(c));
    }
}