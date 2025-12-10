using FileBox.Application.DTOs.Requests.Files;
using FileBox.Application.Validators.Common;
using FluentValidation;

namespace FileBox.Application.Validators.Files;

public class CreateFileRequestValidator : AbstractValidator<CreateFileRequestDto>
{
    public CreateFileRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("File name is required")
            .MaximumLength(255)
            .WithMessage("File name cannot exceed 255 characters")
            .Must(ValidNameAndExtension.BeValidName)
            .WithMessage("File name contains invalid characters. The following are not allowed: \\ / : * ? \" < > |");

        RuleFor(x => x.Extension)
            .NotEmpty()
            .WithMessage("File extension is required")
            .MaximumLength(20)
            .WithMessage("File extension cannot exceed 20 characters")
            .Must(ValidNameAndExtension.BeValidExtension)
            .WithMessage("Extension must contain only alphanumeric characters and cannot start with a dot");

        RuleFor(x => x.FolderId)
            .NotEmpty()
            .WithMessage("Folder id is required");
    }
}