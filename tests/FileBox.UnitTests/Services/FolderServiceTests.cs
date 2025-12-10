using FileBox.Application.DTOs.Requests.Folders;
using FileBox.Application.Repositories.Interfaces;
using FileBox.Application.Services.Implementations;
using FileBox.Application.Services.Interfaces;
using FileBox.Domain.Entities;
using FileBox.Domain.Exceptions;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace FileBox.UnitTests.Services;

public class FolderServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IFolderRepository> _folderRepositoryMock;
    private readonly IFolderService _folderService;
    
    public  FolderServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _folderRepositoryMock = new Mock<IFolderRepository>();
        var loggerMock = new Mock<ILogger<FolderService>>();
        
        _unitOfWorkMock
            .Setup(x => x.Folders)
            .Returns(_folderRepositoryMock.Object);
        _folderService = new FolderService(_unitOfWorkMock.Object, loggerMock.Object);
    }

    #region CreateFolderAsync

    [Fact]
    public async Task CreateFolderAsync_AsRootFolder_ShouldCreate()
    {
        // Arrange
        var folderDto = new CreateFolderRequestDto
        {
            Name = "RootFolder",
            ParentFolderId = null,
        };
        
        _folderRepositoryMock
            .Setup(x => x.FolderExistsAsync(null, folderDto.Name))
            .ReturnsAsync(false);
        
        _folderRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Folder>()))
            .Returns(Task.CompletedTask);
        
        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);
        
        // Act
        var result = await _folderService.CreateFolderAsync(folderDto);
        
        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("RootFolder");
        result.ParentFolderId.Should().BeNull();
        
        _folderRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Folder>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateFolderAsync_AsSubFolder_ShouldCreate()
    {
        // Arrange
        var parentId = Guid.NewGuid();
        var folderDto = new CreateFolderRequestDto
        {
            Name = "SubFolder",
            ParentFolderId = parentId,
        };
        
        _folderRepositoryMock
            .Setup(x => x.ExistsAsync(parentId))
            .ReturnsAsync(true);
        
        _folderRepositoryMock
            .Setup(x => x.FolderExistsAsync(parentId, folderDto.Name))
            .ReturnsAsync(false);
        
        _folderRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Folder>()))
            .Returns(Task.CompletedTask);
        
        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);
        
        // Act
        var result = await _folderService.CreateFolderAsync(folderDto);
        
        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("SubFolder");
        result.ParentFolderId.Should().Be(parentId);
        
        _folderRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Folder>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateFolderAsync_WhenDuplicateExists_ShouldThrowException()
    {
        // Arrange
        var folderDto = new CreateFolderRequestDto
        {
            Name = "Duplicate",
            ParentFolderId = null,
        };
        
        _folderRepositoryMock
            .Setup(x => x.FolderExistsAsync(null, folderDto.Name))
            .ReturnsAsync(true);
        
        // Act
        var act = async () => await _folderService.CreateFolderAsync(folderDto);
        
        // Assert
        await act.Should()
            .ThrowAsync<FileBoxException>()
            .WithMessage("Folder 'Duplicate' already exists in this folder");
        
        _folderRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Folder>()), Times.Never);
    }

    [Fact]
    public async Task CreateFolderAsync_WhenParentDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var parentId = Guid.NewGuid();
        var folderDto = new CreateFolderRequestDto
        {
            Name = "SubFolder",
            ParentFolderId = parentId,
        };

        _folderRepositoryMock
            .Setup(x => x.ExistsAsync(parentId))
            .ReturnsAsync(false);
        
        // Act
        var act =  async () => await _folderService.CreateFolderAsync(folderDto);
        
        // Assert
        await act.Should()
            .ThrowAsync<FolderNotFoundException>()
            .WithMessage($"Folder with ID {parentId} not found");
        
        _folderRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Folder>()), Times.Never);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Test/Folder")]
    [InlineData("Test*Folder")]
    public async Task CreateFolderAsync_WhenInvalidName_ShouldThrowException(string name)
    {
        // Arrange
        var folderDto = new CreateFolderRequestDto
        {
            Name = name,
            ParentFolderId = null,
        };
        
        // Act
        var act =  async () => await _folderService.CreateFolderAsync(folderDto);
        
        // Assert
        await act.Should()
            .ThrowAsync<DomainException>();
        
        _folderRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Folder>()), Times.Never);
    }

    #endregion

    #region DeleteFolderAsync

    [Fact]
    public async Task DeleteFolderAsync_AsRootFolder_ShouldDelete()
    {
        // Arrange
        var folderId =  Guid.NewGuid();
        var folder = Folder.Create("TestFolder", null);
        
        _folderRepositoryMock
            .Setup(x => x.GetByIdAsync(folderId))
            .ReturnsAsync(folder);
        
        _folderRepositoryMock
            .Setup(x => x.GetSubFoldersAsync(folderId))
            .ReturnsAsync(new List<Folder>());
        
        _folderRepositoryMock
            .Setup(x => x.DeleteAsync(It.IsAny<Guid>()))
            .Returns(Task.CompletedTask);
        
        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);
        
        // Act 
        await _folderService.DeleteFolderRecursivelyAsync(folderId);
        
        // Assert
        _folderRepositoryMock.Verify(x => x.DeleteAsync(It.IsAny<Guid>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteFolderAsync_WhenFolderDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var folderId = Guid.NewGuid();

        _folderRepositoryMock
            .Setup(x => x.GetByIdAsync(folderId))
            .ReturnsAsync((Folder?)null);
        
        // Act
        var act =  async () => await _folderService.DeleteFolderRecursivelyAsync(folderId);
        
        // Assert
        await act.Should()
            .ThrowAsync<FolderNotFoundException>()
            .WithMessage($"Folder with ID {folderId} not found");
        
        _folderRepositoryMock.Verify(x => x.DeleteAsync(It.IsAny<Guid>()), Times.Never);
    }

    #endregion
}