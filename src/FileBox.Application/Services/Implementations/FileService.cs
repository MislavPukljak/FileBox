using FileBox.Application.Common.Models;
using FileBox.Application.DTOs.Requests.Files;
using FileBox.Application.DTOs.Responses.Files;
using FileBox.Application.Mappings;
using FileBox.Application.Services.Interfaces;
using FileBox.Domain.Exceptions;
using FileBox.Application.Repositories.Interfaces;
using Microsoft.Extensions.Logging;
using File = FileBox.Domain.Entities.File;
using FileNotFoundException = FileBox.Domain.Exceptions.FileNotFoundException;

namespace FileBox.Application.Services.Implementations;

public class FileService : IFileService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<FileService> _logger;

    public FileService(
        IUnitOfWork unitOfWork,
        ILogger<FileService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<FileResponseDto> CreateFileAsync(CreateFileRequestDto requestDto)
    {
        _logger.LogInformation(
            "Creating file '{FileName}.{Extension}' in folder {FolderId}",
            requestDto.Name,
            requestDto.Extension,
            requestDto.FolderId);

        var file = File.Create(
            requestDto.Name,
            requestDto.Extension,
            requestDto.FolderId);

        var folderExists = await _unitOfWork.Folders.ExistsAsync(file.FolderId);
        if (!folderExists)
        {
            _logger.LogWarning("Cannot create file: Folder {FolderId} not found", file.FolderId);
            throw new FolderNotFoundException(file.FolderId);
        }

        var fileExists = await _unitOfWork.Files.FileExistsInFolderAsync(
            file.FolderId,
            file.Name,
            file.Extension);

        if (fileExists)
        {
            _logger.LogWarning(
                "Cannot create file: File '{FileName}.{Extension}' already exists in folder {FolderId}",
                file.Name,
                file.Extension,
                file.FolderId);
            throw new FileBoxException(
                $"File '{file.Name}.{file.Extension}' already exists in this folder",
                409);
        }

        await _unitOfWork.Files.AddAsync(file);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Successfully created file '{FileName}.{Extension}'", file.Name, file.Extension);

        return file.ToDto();
    }

    public async Task<FileResponseDto> GetByIdAsync(Guid id)
    {
        _logger.LogDebug("Retrieving file {FileId}", id);

        var file = await _unitOfWork.Files.GetByIdAsync(id);
        if (file == null)
        {
            _logger.LogWarning("File {FileId} not found", id);
            throw new FileNotFoundException(id);
        }

        return file.ToDto();
    }

    public async Task<PagedResult<FileResponseDto>> GetAllPagedAsync(int pageNumber, int pageSize)
    {
        _logger.LogDebug("Retrieving all files (page {PageNumber}, size {PageSize})", pageNumber, pageSize);

        var pagedResult = await _unitOfWork.Files.GetAllPagedAsync(pageNumber, pageSize);

        return new PagedResult<FileResponseDto>
        {
            Items = pagedResult.Items.ToDto().ToList(),
            TotalCount = pagedResult.TotalCount,
            PageNumber = pagedResult.PageNumber,
            PageSize = pagedResult.PageSize,
            TotalPages = pagedResult.TotalPages,
        };
    }

    public async Task<IEnumerable<FileResponseDto>> GetByFolderIdAsync(Guid folderId)
    {
        _logger.LogDebug("Retrieving files in folder {FolderId}", folderId);

        var folderExists = await _unitOfWork.Folders.ExistsAsync(folderId);

        if (!folderExists)
        {
            _logger.LogWarning("Cannot retrieve files: Folder {FolderId} not found", folderId);
            throw new FolderNotFoundException(folderId);
        }

        var files = await _unitOfWork.Files.GetByFolderIdAsync(folderId);

        return files.ToDto();
    }

    public async Task<PagedResult<FileResponseDto>> GetByFolderIdPagedAsync(
        Guid folderId,
        int pageNumber,
        int pageSize)
    {
        _logger.LogDebug(
            "Retrieving files in folder {FolderId} (page {PageNumber}, size {PageSize})",
            folderId,
            pageNumber,
            pageSize);

        var folderExists = await _unitOfWork.Folders.ExistsAsync(folderId);
        if (!folderExists)
        {
            _logger.LogWarning("Cannot retrieve files: Folder {FolderId} not found", folderId);
            throw new FolderNotFoundException(folderId);
        }

        var pagedResult = await _unitOfWork.Files.GetByFolderIdPagedAsync(
            folderId,
            pageNumber,
            pageSize);

        return new PagedResult<FileResponseDto>
        {
            Items = pagedResult.Items.ToDto().ToList(),
            TotalCount = pagedResult.TotalCount,
            PageNumber = pagedResult.PageNumber,
            PageSize = pagedResult.PageSize,
            TotalPages = pagedResult.TotalPages,
        };
    }

    public async Task<IEnumerable<FileResponseDto>> SearchByExactNameAsync(string name, Guid? folderId = null)
    {
        _logger.LogDebug("Searching for files with exact name '{FileName}' in folder {FolderId}", name, folderId);

        if (folderId.HasValue)
        {
            var folderExists = await _unitOfWork.Folders.ExistsAsync(folderId.Value);

            if (!folderExists)
            {
                _logger.LogWarning("Cannot search files: Folder {FolderId} not found", folderId);
                throw new FolderNotFoundException(folderId.Value);
            }
        }

        var files = await _unitOfWork.Files.SearchByExactNameAsync(name, folderId);

        return files.ToDto();
    }

    public async Task<IEnumerable<FileResponseDto>> GetTopStartingWithAsync(
        string prefix,
        Guid? folderId = null,
        int top = 10)
    {
        _logger.LogDebug(
            "Searching for top {Top} files starting with '{Prefix}' in folder {FolderId}",
            top,
            prefix,
            folderId);

        if (folderId.HasValue)
        {
            var folderExists = await _unitOfWork.Folders.ExistsAsync(folderId.Value);
            if (!folderExists)
            {
                _logger.LogWarning("Cannot search files: Folder {FolderId} not found", folderId);
                throw new FolderNotFoundException(folderId.Value);
            }
        }

        var files = await _unitOfWork.Files.GetTopStartingWithAsync(prefix, folderId, top);

        return files.ToDto();
    }

    public async Task<PagedResult<FileResponseDto>> GetByExtensionAsync(
        string extension,
        int pageNumber,
        int pageSize)
    {
        _logger.LogDebug(
            "Retrieving files with extension '{Extension}' (page {PageNumber}, size {PageSize})",
            extension,
            pageNumber,
            pageSize);

        var pagedResult = await _unitOfWork.Files.GetByExtensionAsync(extension, pageNumber, pageSize);

        return new PagedResult<FileResponseDto>
        {
            Items = pagedResult.Items.ToDto().ToList(),
            TotalCount = pagedResult.TotalCount,
            PageNumber = pagedResult.PageNumber,
            PageSize = pagedResult.PageSize,
            TotalPages = pagedResult.TotalPages,
        };
    }

    public async Task<FileResponseDto> UpdateAsync(Guid id, UpdateFileRequestDto requestDto)
    {
        _logger.LogInformation(
            "Updating file {FileId} with new values: '{FileName}.{Extension}', FolderId: {FolderId}",
            id,
            requestDto.Name,
            requestDto.Extension,
            requestDto.FolderId);

        var file = await _unitOfWork.Files.GetByIdAsync(id);
        if (file == null)
        {
            _logger.LogWarning("Cannot update: File {FileId} not found", id);
            throw new FileNotFoundException(id);
        }

        var folderExists = await _unitOfWork.Folders.ExistsAsync(requestDto.FolderId);
        if (!folderExists)
        {
            _logger.LogWarning("Cannot update file: Folder {FolderId} not found", requestDto.FolderId);
            throw new FolderNotFoundException(requestDto.FolderId);
        }

        var duplicateExists = await _unitOfWork.Files.FileExistsInFolderAsync(
            requestDto.FolderId,
            requestDto.Name,
            requestDto.Extension);

        if (duplicateExists)
        {
            var duplicateFiles = await _unitOfWork.Files.SearchByExactNameAsync(
                requestDto.Name,
                requestDto.FolderId);

            var isDifferentFile = duplicateFiles.Any(x =>
                x.Extension == requestDto.Extension && x.Id != id);

            if (isDifferentFile)
            {
                _logger.LogWarning(
                    "Cannot update file: File '{FileName}' already exists in Folder {FolderId}",
                    requestDto.Name,
                    requestDto.FolderId);
                throw new FileBoxException(
                    $"File '{requestDto.Name}.{requestDto.Extension}' already exists in this folder",
                    409);
            }
        }

        file.Rename(requestDto.Name, requestDto.Extension);

        if (file.FolderId != requestDto.FolderId)
        {
            file.MoveTo(requestDto.FolderId);
        }

        _unitOfWork.Files.Update(file);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Successfully updated file {FileId}", id);

        return file.ToDto();
    }

    public async Task DeleteAsync(Guid id)
    {
        _logger.LogInformation("Deleting file {FileId}", id);

        var file = await _unitOfWork.Files.GetByIdAsync(id);
        if (file == null)
        {
            _logger.LogWarning("Cannot delete: File {FileId} not found", id);
            throw new FileNotFoundException(id);
        }

        await _unitOfWork.Files.DeleteAsync(id);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Successfully deleted file {FileId}", id);
    }
}
