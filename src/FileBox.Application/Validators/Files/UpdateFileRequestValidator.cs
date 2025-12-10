using FileBox.Application.DTOs.Requests.Files;
using FileBox.Application.Validators.Common;
using FluentValidation;

namespace FileBox.Application.Validators.Files;

public class UpdateFileRequestValidator : AbstractValidator<UpdateFileRequestDto>
{
    public UpdateFileRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name is required.")
            .MaximumLength(255)
            .WithMessage("Name must not exceed 255 characters.")
            .Must(ValidNameAndExtension.BeValidName)
            .WithMessage("File name contains invalid characters. The following are not allowed: \\ / : * ? \" < > |");
        
        RuleFor(x => x.Extension)
            .NotEmpty()
            .WithMessage("Extension is required.")
            .MaximumLength(20)
            .WithMessage("Extension must not exceed 20 characters.")
            .Must(ValidNameAndExtension.BeValidExtension)
            .WithMessage("Extension must contain only alphanumeric characters and cannot start with a dot");

        RuleFor(x => x.FolderId)
            .NotEmpty()
            .WithMessage("FolderId is required.");
    }
}