using FileBox.Application.DTOs.Requests.Files;
using FileBox.Application.Repositories.Interfaces;
using FileBox.Application.Services.Implementations;
using FileBox.Application.Services.Interfaces;
using FileBox.Domain.Exceptions;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using File = FileBox.Domain.Entities.File;
using Moq;
using FileNotFoundException = FileBox.Domain.Exceptions.FileNotFoundException;

namespace FileBox.UnitTests.Services;

public class FileServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IFileRepository> _fileRepositoryMock;
    private readonly Mock<IFolderRepository> _folderRepositoryMock;
    private readonly IFileService _fileService;

    public FileServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _fileRepositoryMock = new Mock<IFileRepository>();
        _folderRepositoryMock = new Mock<IFolderRepository>();
        var loggerMock = new Mock<ILogger<FileService>>();

        // Setup repository properties on UnitOfWork
        _unitOfWorkMock.Setup(x => x.Files).Returns(_fileRepositoryMock.Object);
        _unitOfWorkMock.Setup(x => x.Folders).Returns(_folderRepositoryMock.Object);
        
        _fileService = new FileService(
            _unitOfWorkMock.Object,
            loggerMock.Object);
    }

    #region CreateFileAsync

    [Fact]
    public async Task CreateFileAsync_WithValidData_ShouldCreateFileSuccessfully()
    {
        // Arrange
        var folderId = Guid.NewGuid();
        var fileDto = new CreateFileRequestDto
        {
            Name = "TestDocument",
            Extension = "pdf",
            FolderId = folderId,
        };
        
        _folderRepositoryMock
            .Setup(x => x.ExistsAsync(folderId))
            .ReturnsAsync(true);
        
        _fileRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<File>()))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);
        
        // Act
        var result = await _fileService.CreateFileAsync(fileDto);
        
        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("TestDocument");
        result.Extension.Should().Be("pdf");
        result.FolderId.Should().Be(folderId);
        
        _fileRepositoryMock.Verify(x => x.AddAsync(It.IsAny<File>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateFileAsync_WhenFolderDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var folderId = Guid.NewGuid();
        var fileDto = new CreateFileRequestDto
        {
            Name = "TestDocument",
            Extension = "pdf",
            FolderId = folderId,
        };
        
        _folderRepositoryMock
            .Setup(x => x.ExistsAsync(folderId))
            .ReturnsAsync(false);
        
        // Act
        Func<Task> act = async () => await _fileService.CreateFileAsync(fileDto);
        
        // Assert
        await act.Should()
            .ThrowAsync <FolderNotFoundException>()
            .WithMessage($"Folder with ID {folderId} not found");
        
        _fileRepositoryMock.Verify(x => x.AddAsync(It.IsAny<File>()), Times.Never);
    }

    [Fact]
    public async Task CreateFileAsync_WhenDuplicateExists_ShouldThrowException()
    {
        // Arrange
        var folderId = Guid.NewGuid();
        var fileDto = new CreateFileRequestDto
        {
            Name = "Duplicate",
            Extension = "txt",
            FolderId = folderId,
        };
        
        _folderRepositoryMock
            .Setup(x => x.ExistsAsync(folderId))
            .ReturnsAsync(true);

        _fileRepositoryMock
            .Setup(x => x.FileExistsInFolderAsync(
                folderId,
                fileDto.Name,
                "txt"))
            .ReturnsAsync(true);

        // Act
        var act = async () => await _fileService.CreateFileAsync(fileDto);
        
        // Assert
        await act.Should()
            .ThrowAsync<FileBoxException>()
            .WithMessage($"File 'Duplicate.txt' already exists in this folder");
        _fileRepositoryMock.Verify(x => x.AddAsync(It.IsAny<File>()), Times.Never);
    }

    [Theory]
    [InlineData("", "pdf")]
    [InlineData("Test/File", "pdf")]
    [InlineData("Test", "")]
    public async Task CreateFileAsync_WithInvalidData_ShouldThrowDomainException(
        string name,
        string extension)
    {
        // Arrange
        var fileDto = new CreateFileRequestDto
        {
            Name = name,
            Extension = extension,
            FolderId = Guid.NewGuid(),
        };

        _folderRepositoryMock
            .Setup(x => x.ExistsAsync(It.IsAny<Guid>()))
            .ReturnsAsync(true);
        
        // Act
        var act =  async () => await _fileService.CreateFileAsync(fileDto);
        
        // Assert
        await act.Should()
            .ThrowAsync<DomainException>();
    }

    #endregion

    #region GetByIdAsync

    [Fact]
    public async Task GetByIdAsync_WhenFileExists_ShouldReturnFile()
    {
        // Arrange
        var fileId = Guid.NewGuid();
        var folderId =  Guid.NewGuid();
        var file = File.Create("Document", "pdf", folderId);

        typeof(Domain.Entities.BaseEntity)
            .GetProperty("Id")!
            .SetValue(file, fileId);
        
        _fileRepositoryMock
            .Setup(x => x.GetByIdAsync(fileId))
            .ReturnsAsync(file);
        
        // Act
        var result = await _fileService.GetByIdAsync(fileId);
        
        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(fileId);
        result.Name.Should().Be("Document");
        result.Extension.Should().Be("pdf");
    }

    [Fact]
    public async Task GetByIdAsync_WhenFileDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var fileId = Guid.NewGuid();

        _fileRepositoryMock
            .Setup(x => x.GetByIdAsync(fileId))
            .ReturnsAsync((File?)null);
        
        // Act
        var act =  async () => await _fileService.GetByIdAsync(fileId);
        
        // Assert
        await act.Should()
            .ThrowAsync<FileNotFoundException>()
            .WithMessage($"File with ID {fileId} not found");
    }

    #endregion

    #region UpdateFileAsync

    [Fact]
    public async Task UpdateFileAsync_WithValidData_ShouldUpdateFile()
    {
        // Arrange
        var fileId = Guid.NewGuid();
        var folderId =  Guid.NewGuid();

        var file = CreateFileWithId(fileId, "OldName","pdf", folderId);
        
        var updateDto = new UpdateFileRequestDto
        {
            Name = "NewName",
            Extension = "pdf",
            FolderId = folderId,
        };
        
        _fileRepositoryMock
            .Setup(x => x.GetByIdAsync(fileId))
            .ReturnsAsync(file);
        
        _folderRepositoryMock
            .Setup(x => x.ExistsAsync(folderId))
            .ReturnsAsync(true);
        
        _fileRepositoryMock
            .Setup(x => x.FileExistsInFolderAsync(folderId, updateDto.Name, updateDto.Extension))
            .ReturnsAsync(false);
        
        _fileRepositoryMock
            .Setup(x => x.Update(It.IsAny<File>()));
        
        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);
        
        // Act
        var result = await _fileService.UpdateAsync(fileId, updateDto);
        
        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("NewName");
        result.Extension.Should().Be("pdf");
        
        _fileRepositoryMock.Verify(x => x.Update(It.IsAny<File>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    #endregion

    #region DeleteFileAsync

    [Fact]
    public async Task DeleteFileAsync_WhenFileExists_ShouldDeleteFile()
    {
        // Arrange
        var fileId = Guid.NewGuid();
        var folderId =  Guid.NewGuid();

        var file = CreateFileWithId(fileId, "Document","pdf", folderId);
        
        _fileRepositoryMock
            .Setup(x => x.GetByIdAsync(fileId))
            .ReturnsAsync(file);
        
        _fileRepositoryMock
            .Setup(x => x.DeleteAsync(fileId))
            .Returns(Task.CompletedTask);
        
        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);
        
        // Act
        await _fileService.DeleteAsync(fileId);
        
        // Assert
        _fileRepositoryMock.Verify(x => x.DeleteAsync(fileId), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteFileAsync_WhenFileDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var fileId = Guid.NewGuid();
        
        _fileRepositoryMock
            .Setup(x => x.GetByIdAsync(fileId))
            .ReturnsAsync((File?)null);
        
        // Act
        var act = async () => await _fileService.DeleteAsync(fileId);
        
        // Assert
        await act.Should()
            .ThrowAsync<FileNotFoundException>();
        _fileRepositoryMock.Verify(x => x.DeleteAsync(It.IsAny<Guid>()), Times.Never);
    }

    #endregion

    private File CreateFileWithId(
        Guid id,
        string name,
        string extension,
        Guid folderId)
    {
        var file = File.Create(name, extension, folderId);
        
        typeof(Domain.Entities.BaseEntity).GetProperty("Id")!.SetValue(file, id);
        return file;
    }
}