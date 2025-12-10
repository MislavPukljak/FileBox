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
        _logger.LogInformation($"Creating file '{requestDto.Name}.{requestDto.Extension}' in folder {requestDto.FolderId}");

        var file = File.Create(
            requestDto.Name,
            requestDto.Extension,
            requestDto.FolderId);

        var folderExists = await _unitOfWork.Folders.ExistsAsync(file.FolderId);
        if (!folderExists)
        {
            _logger.LogWarning($"Cannot create file: Folder {file.FolderId} not found");
            throw new FolderNotFoundException(file.FolderId);
        }

        var fileExists = await _unitOfWork.Files.FileExistsInFolderAsync(
            file.FolderId,
            file.Name,
            file.Extension);

        if (fileExists)
        {
            _logger.LogWarning($"Cannot create file: File '{file.Name}.{file.Extension}' already exists in folder {file.FolderId}");
            throw new FileBoxException(
                $"File '{file.Name}.{file.Extension}' already exists in this folder",
                409);
        }

        await _unitOfWork.Files.AddAsync(file);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation($"Successfully created file {file.Name}.{file.Extension}");

        return file.ToDto();
    }

    public async Task<FileResponseDto> GetByIdAsync(Guid id)
    {
        _logger.LogDebug($"Retrieving file {id}");

        var file = await _unitOfWork.Files.GetByIdAsync(id);
        if (file == null)
        {
            _logger.LogWarning($"File {id} not found");
            throw new FileNotFoundException(id);
        }

        return file.ToDto();
    }

    public async Task<PagedResult<FileResponseDto>> GetAllPagedAsync(int pageNumber, int pageSize)
    {
        _logger.LogDebug($"Retrieving all files (page {pageNumber}, size {pageSize})");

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
        _logger.LogDebug($"Retrieving files in folder {folderId}");

        var folderExists = await _unitOfWork.Folders.ExistsAsync(folderId);

        if (!folderExists)
        {
            _logger.LogWarning($"Cannot retrieve files: Folder {folderId} not found");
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
        _logger.LogDebug($"Retrieving files in folder {folderId} (page {pageNumber}, size {pageSize})");

        var folderExists = await _unitOfWork.Folders.ExistsAsync(folderId);
        if (!folderExists)
        {
            _logger.LogWarning($"Cannot retrieve files: Folder {folderId} not found");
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
        _logger.LogDebug($"Searching for files with exact name '{name}' in folder {folderId}");

        if (folderId.HasValue)
        {
            var folderExists = await _unitOfWork.Folders.ExistsAsync(folderId.Value);

            if (!folderExists)
            {
                _logger.LogWarning($"Cannot search files: Folder {folderId} not found");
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
        _logger.LogDebug($"Searching for top {top} files starting with '{prefix}' in folder {folderId}");

        if (folderId.HasValue)
        {
            var folderExists = await _unitOfWork.Folders.ExistsAsync(folderId.Value);
            if (!folderExists)
            {
                _logger.LogWarning($"Cannot search files: Folder {folderId} not found");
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
        _logger.LogDebug($"Retrieving files with extension '{extension}' (page {pageNumber}, size {pageSize}");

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
        _logger.LogInformation($"Updating file {id} with new values: '{requestDto.Name}.{requestDto.Extension}', FolderId: {requestDto.FolderId}");

        var file = await _unitOfWork.Files.GetByIdAsync(id);
        if (file == null)
        {
            _logger.LogWarning($"Cannot update: File {id} not found");
            throw new FileNotFoundException(id);
        }

        var folderExists = await _unitOfWork.Folders.ExistsAsync(requestDto.FolderId);
        if (!folderExists)
        {
            _logger.LogWarning($"Cannot update file: Folder {requestDto.FolderId} not found");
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
                _logger.LogWarning($"Cannot update file: File '{requestDto.Name}' already exists in Folder {requestDto.FolderId}");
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

        _logger.LogInformation($"Successfully updated file {id}");

        return file.ToDto();
    }

    public async Task DeleteAsync(Guid id)
    {
        _logger.LogInformation($"Deleting  file {id}");
        
        var file = await _unitOfWork.Files.GetByIdAsync(id);
        if (file == null)
        {
            _logger.LogWarning($"Cannot delete: File {id} not found");
            throw new FileNotFoundException(id);
        }

        await _unitOfWork.Files.DeleteAsync(id);
        await _unitOfWork.SaveChangesAsync();
        
        _logger.LogInformation($"Successfully deleted file {id}");
    }
}
