namespace FileBox.Domain.Constants;

public static class FileSystemConstants
{
    public static readonly char[] InvalidNameChars = ['\\', '/', ':', '*', '?', '"', '<', '>', '|'];
    public const int MaxNameLength = 255;
}