using FluentValidation;

namespace NexusCore.Application.Branches.Commands.DeleteBranch;

/// <summary>
/// Validator for <see cref="DeleteBranchCommand"/>.
/// </summary>
public sealed class DeleteBranchCommandValidator : AbstractValidator<DeleteBranchCommand>
{
    public DeleteBranchCommandValidator()
    {
        // ID: Required, cannot be empty GUID
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Branch ID is required.")
            .Must(id => id != Guid.Empty).WithMessage("Branch ID cannot be empty.");
    }
}
