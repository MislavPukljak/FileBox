using FileBox.Application.DTOs.Requests.Folders;
using FileBox.Application.Validators.Common;
using FluentValidation;

namespace FileBox.Application.Validators.Folders;

public class UpdateFolderRequestValidator : AbstractValidator<UpdateFolderRequestDto>
{
    public UpdateFolderRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Folder name is required.")
            .MaximumLength(255)
            .WithMessage("Folder name must not exceed 255 characters.")
            .Must(ValidNameAndExtension.BeValidName)
            .WithMessage("Folder name contains invalid characters. The following are not allowed: \\ / : * ? \" < > |");

        RuleFor(x => x.ParentFolderId)
            .NotEmpty()
            .When(x => x.ParentFolderId.HasValue)
            .WithMessage("Parent folder ID cannot be an empty Guid");
    }
}