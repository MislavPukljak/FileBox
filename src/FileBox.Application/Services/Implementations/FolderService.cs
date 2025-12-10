using FileBox.Application.Common.Models;
using FileBox.Application.DTOs.Requests.Folders;
using FileBox.Application.DTOs.Responses.Folders;
using FileBox.Application.Mappings;
using FileBox.Application.Repositories.Interfaces;
using FileBox.Application.Services.Interfaces;
using FileBox.Domain.Entities;
using FileBox.Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace FileBox.Application.Services.Implementations;

public class FolderService : IFolderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<FolderService> _logger;

    public FolderService(
        IUnitOfWork unitOfWork,
        ILogger<FolderService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }
    
    public async Task<FolderResponseDto> CreateFolderAsync(CreateFolderRequestDto requestDto)
    {
        _logger.LogInformation($"Creating folder '{requestDto.Name}' with parent folder {requestDto.ParentFolderId}");

        var folder = Folder.Create(requestDto.Name, requestDto.ParentFolderId);

        if (folder.ParentFolderId.HasValue)
        {
            var parentExists = await _unitOfWork.Folders.ExistsAsync(folder.ParentFolderId.Value);
            if (!parentExists)
            {
                _logger.LogWarning($"Cannot create folder: Parent folder {requestDto.ParentFolderId} not found");
                throw new FolderNotFoundException(folder.ParentFolderId.Value);
            }
        }

        var folderExists = await _unitOfWork.Folders.FolderExistsAsync(
            folder.ParentFolderId,
            folder.Name);
        if (folderExists)
        {
            _logger.LogWarning($"Cannot create folder: Folder {folder.Name} is already exists in parent folder {folder.ParentFolderId}");
            throw new FileBoxException($"Folder '{folder.Name}' already exists in this folder",
                409);
        }

        await _unitOfWork.Folders.AddAsync(folder);
        await _unitOfWork.SaveChangesAsync();
        
        _logger.LogInformation($"Successfully created folder '{folder.Name}' with ID {folder.Id}");

        return folder.ToDto();
    }

    public async Task<FolderResponseDto> GetByIdAsync(Guid id)
    {
        _logger.LogDebug($"Retrieving folder {id}");
        
        var folder = await _unitOfWork.Folders.GetByIdAsync(id);
        if (folder == null)
        {
            _logger.LogWarning($"Folder {id} not found");
            throw new FolderNotFoundException(id);
        }
        
        return folder.ToDto();
    }

    public async Task<FolderDetailResponseDto> GetByIdWithDetailsAsync(Guid id)
    {
        _logger.LogDebug($"Retrieving folder {id} with details (subfolders and files)");
        
        var folder = await _unitOfWork.Folders.GetByIdWithDetailsAsync(id);
        if (folder == null)
        {
            _logger.LogWarning($"Folder {id} not found");
            throw new FolderNotFoundException(id);
        }

        return folder.ToDetailDto();
    }

    public async Task<PagedResult<FolderResponseDto>> GetAllPagedAsync(int pageNumber, int pageSize)
    {
        _logger.LogDebug($"Retrieving all folders (page {pageNumber}, size {pageSize})");
        
        var pagedResult = await _unitOfWork.Folders.GetAllPagedAsync(pageNumber, pageSize);

        return new PagedResult<FolderResponseDto>
        {
            Items = pagedResult.Items.Select(i => i.ToDto()).ToList(),
            TotalCount = pagedResult.TotalCount,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalPages = pagedResult.TotalPages,
        };
    }

    public async Task<IEnumerable<FolderResponseDto>> GetSubFolderAsync(Guid parentId)
    {
        _logger.LogDebug($"Retrieving subfolders of folder {parentId}");
        
        var parentExists = await _unitOfWork.Folders.ExistsAsync(parentId);
        if (!parentExists)
        {
            _logger.LogWarning($"Cannot retrieve subfolder: Parent folder {parentId} not found");
            throw new FolderNotFoundException(parentId);
        }
        
        var subFolders = await _unitOfWork.Folders.GetSubFoldersAsync(parentId);
        
        return  subFolders.Select(i => i.ToDto());
    }

    public async Task<IEnumerable<FolderResponseDto>> SearchByExactNameAsync(
        string name,
        Guid? parentFolderId = null)
    {
        _logger.LogDebug($"Searching for folders with exact name '{name}' in parent folder {parentFolderId}");

        if (parentFolderId.HasValue)
        {
            var parentExists = await _unitOfWork.Folders.ExistsAsync(parentFolderId.Value);
            if (!parentExists)
            {
                _logger.LogWarning($"Cannot search folder: Parent folder {parentFolderId} not found");
                throw new FolderNotFoundException(parentFolderId.Value);
            }
        }
        
        var folders = await _unitOfWork.Folders.SearchByExactNameAsync(name, parentFolderId);

        return folders.ToDto();
    }

    public async Task<IEnumerable<FolderResponseDto>> GetTopStartingWithAsync(
        string prefix,
        Guid? parentFolderId = null,
        int top = 10)
    {
        _logger.LogDebug($"Searching for top {top} folders starting with '{prefix}' in parent folder {parentFolderId}");

        if (parentFolderId.HasValue)
        {
            var parentExists = await _unitOfWork.Folders.ExistsAsync(parentFolderId.Value);
            if (!parentExists)
            {
                _logger.LogWarning($"Cannot search folder: Parent folder {parentFolderId} not found");
                throw new FolderNotFoundException(parentFolderId.Value);
            }
        }

        var folders = await _unitOfWork.Folders.GetTopStartingWithAsync(
            prefix,
            parentFolderId,
            top);
        
        return folders.ToDto();
    }

    public async Task<FolderResponseDto> UpdateAsync(Guid id, UpdateFolderRequestDto requestDto)
    {
        _logger.LogInformation(
            $"Updating folder {id} with new values: Name='{requestDto.Name}', ParentFolderID={requestDto.ParentFolderId}");
        
        var folder = await _unitOfWork.Folders.GetByIdAsync(id);
        if (folder == null)
        {
            _logger.LogWarning($"Cannot update folder: Folder {id} not found");
            throw new FolderNotFoundException(id);
        }

        if (requestDto.ParentFolderId.HasValue)
        {
            var parentExists = await _unitOfWork.Folders.ExistsAsync(requestDto.ParentFolderId.Value);
            if (!parentExists)
            {
                _logger.LogWarning($"Cannot update: Parent folder {requestDto.ParentFolderId} not found");
                throw new FolderNotFoundException(requestDto.ParentFolderId.Value);
            }

            if (requestDto.ParentFolderId.Value == id)
            {
                _logger.LogWarning($"Cannot update folder: Cannot move folder {id} into itself");
                throw new FileBoxException(
                    $"Cannot move a folder into itself",
                    400);
            }

            if (await IsDescendantOfAsync(id, requestDto.ParentFolderId.Value))
            {
                _logger.LogWarning($"Cannot update folder: Cannot move folder {id} into its own descendant {requestDto.ParentFolderId}");
                throw new FileBoxException(
                    "Cannot move a folder into its own descendant",
                    400);
            }
        }

        var duplicateExists = await _unitOfWork.Folders.FolderExistsAsync(
            requestDto.ParentFolderId,
            requestDto.Name);

        if (duplicateExists)
        {
            var duplicateFolder = await _unitOfWork.Folders.SearchByExactNameAsync(
                requestDto.Name,
                requestDto.ParentFolderId);

            var isDifferentFolder = duplicateFolder.Any(x =>
                x.Id != id);

            if (isDifferentFolder)
            {
                _logger.LogWarning($"Cannot update folder: Folder '{requestDto.Name}' already exists in parent folder {requestDto.ParentFolderId}");
                throw new FileBoxException(
                    $"Folder '{requestDto.Name}' already exists in this location",
                    409);
            }
        }
        
        folder.Rename(requestDto.Name);

        if (folder.ParentFolderId != requestDto.ParentFolderId)
        {
            folder.MoveTo(requestDto.ParentFolderId);
        }

        _unitOfWork.Folders.Update(folder);
        await _unitOfWork.SaveChangesAsync();
        
        _logger.LogInformation($"Successfully updated folder {id}");

        return folder.ToDto();
    }

    public async Task DeleteFolderRecursivelyAsync(Guid id)
    {
        _logger.LogInformation($"Deleting folder {id} recursively (including all subfolders and files)");

        var folder = await _unitOfWork.Folders.GetByIdAsync(id);

        if (folder == null)
        {
            _logger.LogWarning($"Cannot delete: Folder {id} not found");
            throw new FolderNotFoundException(id);
        }

        await DeleteSubFoldersRecursivelyAsync(id);
        
        await _unitOfWork.Folders.DeleteAsync(id);
        await _unitOfWork.SaveChangesAsync();
        _logger.LogInformation($"Successfully deleted folder {id} and all its contents");
    }

    private async Task DeleteSubFoldersRecursivelyAsync(Guid parentId)
    {
        var subFolders = await _unitOfWork.Folders.GetSubFoldersAsync(parentId);

        foreach (var subFolder in subFolders)    
        {
            await DeleteSubFoldersRecursivelyAsync(subFolder.Id);
            
            await _unitOfWork.Folders.DeleteAsync(subFolder.Id);
        }
    }

    private async Task<bool> IsDescendantOfAsync(Guid ancestorId, Guid targetId)
    {
        var currentFolder = await _unitOfWork.Folders.GetByIdAsync(targetId);

        while (currentFolder?.ParentFolderId != null)
        {
            if (currentFolder.ParentFolderId.Value == ancestorId)
            {
                return true;
            }

            currentFolder = await _unitOfWork.Folders.GetByIdAsync(currentFolder.ParentFolderId.Value);
        }
        
        return false;
    }
}