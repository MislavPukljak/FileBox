using FileBox.Application.DTOs.Requests.Files;
using FileBox.Application.Validators.Files;
using FluentAssertions;

namespace FileBox.UnitTests.Validators;

public class CreateFileRequestValidatorTests
{
    private readonly CreateFileRequestValidator _validator;

    public CreateFileRequestValidatorTests()
    {
        _validator = new CreateFileRequestValidator();
    }

    #region Valid

    [Fact]
    public void Validate_WithValidData_ShouldPass()
    {
        // Arrange
        var fileDto = new CreateFileRequestDto
        {
            Name = "ValidFileName",
            Extension = "pdf",
            FolderId = Guid.NewGuid(),
        };

        // Act
        var result = _validator.Validate(fileDto);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Theory]
    [InlineData("document", "pdf")]
    [InlineData("my-file", "txt")]
    [InlineData("file_name", "docx")]
    [InlineData("File123", "xlsx")]
    public void Validate_WithVariousValidNames_ShouldPass(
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

        // Act
        var result = _validator.Validate(fileDto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("pdf")]
    [InlineData("txt")]
    [InlineData("docx")]
    [InlineData("jpg")]
    [InlineData("png")]
    public void Validate_WithCommonExtensions_ShouldPass(string extension)
    {
        // Arrange
        var fileDto = new CreateFileRequestDto
        {
            Name = "testfile",
            Extension = extension,
            FolderId = Guid.NewGuid(),
        };

        // Act
        var result = _validator.Validate(fileDto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    #endregion

    #region Name

    [Theory]
    [InlineData("")]
    [InlineData("    ")]
    public void Validate_EmptyOrWhitespaceName_ShouldFail(string name)
    {
        // Arrange
        var fileDto = new CreateFileRequestDto
        {
            Name = name,
            Extension = "pdf",
            FolderId = Guid.NewGuid(),
        };

        // Act
        var result = _validator.Validate(fileDto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Name");
        result.Errors[0].ErrorMessage.Should().Contain("File name is required");
        result.Errors[1].ErrorMessage.Should().Contain("File name contains invalid characters.");
    }

    [Fact]
    public void Validate_WithNameExceedingMaxLength_ShouldFail()
    {
        // Arrange
        var longName = new string('a', 256);
        var fileDto = new CreateFileRequestDto
        {
            Name = longName,
            Extension = "pdf",
            FolderId = Guid.NewGuid(),
        };

        // Act
        var result = _validator.Validate(fileDto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "Name" &&
            e.ErrorMessage.Contains("255"));
    }

    [Theory]
    [InlineData("file/name")]
    [InlineData("file\\name")]
    [InlineData("file:name")]
    [InlineData("file*name")]
    [InlineData("file\"name")]
    [InlineData("file<name")]
    public void Validate_WithInvalidCharactersInName_ShouldFail(string invalidName)
    {
        // Arrange
        var fileDto = new CreateFileRequestDto
        {
            Name = invalidName,
            Extension = "pdf",
            FolderId = Guid.NewGuid(),
        };

        // Act
        var result = _validator.Validate(fileDto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "Name" &&
            e.ErrorMessage.Contains("File name contains invalid characters."));
    }

    #endregion

    #region Extension

    [Fact]
    public void Validate_WithEmptyExtension_ShouldFail()
    {
        // Arrange 
        var fileDto = new CreateFileRequestDto
        {
            Name = "document",
            Extension = "",
            FolderId = Guid.NewGuid(),
        };

        // Act 
        var result = _validator.Validate(fileDto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x =>
            x.PropertyName == "Extension");
    }

    [Fact]
    public void Validate_WithExtensionExceedingMaxLength_ShouldFail()
    {
        // Arrange
        var longExtension = new string('a', 21);
        var fileDto = new CreateFileRequestDto
        {
            Name = "document",
            Extension = longExtension,
            FolderId = Guid.NewGuid(),
        };

        // Act
        var result = _validator.Validate(fileDto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x =>
            x.PropertyName == "Extension" &&
            x.ErrorMessage.Contains("20"));
    }

    [Theory]
    [InlineData(".pdf")]
    [InlineData("PDF")]
    [InlineData("pDf")]
    public void Validate_ShouldPass(string extension)
    {
        // Arrange
        var fileDto = new CreateFileRequestDto
        {
            Name = "document",
            Extension = extension,
            FolderId = Guid.NewGuid(),
        };

        // Act
        var result = _validator.Validate(fileDto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("pdf!")]
    [InlineData("pdf.txt")]
    [InlineData("pdf/txt")]
    public void Validate_WithInvalidExtension_ShouldFail(string invalidExtension)
    {
        // Arrange
        var fileDto = new CreateFileRequestDto
        {
            Name = "document",
            Extension = invalidExtension,
            FolderId = Guid.NewGuid(),
        };

        // Act
        var result = _validator.Validate(fileDto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x =>
            x.PropertyName == "Extension");
    }

    #endregion

    #region FolderId

    [Fact]
    public void Validate_WithEmptyFolderId_ShouldFail()
    {
        // Arrange 
        var fileDto = new CreateFileRequestDto
        {
            Name = "document",
            Extension = "pdf",
            FolderId = Guid.Empty,
        };

        // Act
        var result = _validator.Validate(fileDto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x =>
            x.PropertyName == "FolderId" &&
            x.ErrorMessage.Contains("Folder id is required"));
    }

    #endregion

    #region Multiple Errors

    [Fact]
    public void Validate_WithMultipleErrors_ShouldFail()
    {
        // Arrange
        var fileDto = new CreateFileRequestDto
        {
            Name = "",
            Extension = "",
            FolderId = Guid.Empty,
        };

        // Act
        var result = _validator.Validate(fileDto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().HaveCount(5);
        result.Errors.Should().Contain(x =>
            x.PropertyName == "Name");
        result.Errors.Should().Contain(x =>
            x.PropertyName == "Extension");
        result.Errors.Should().Contain(x =>
            x.PropertyName == "FolderId");
    }

    #endregion
}