using FluentValidation;

namespace NexusCore.Application.Branches.Commands;

/// <summary>
/// Validator for the UpdateBranchNameCommand.
/// </summary>
public sealed class UpdateBranchNameCommandValidator : AbstractValidator<UpdateBranchNameCommand>
{
    public UpdateBranchNameCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Branch ID is required.");

        RuleFor(x => x.Value)
            .NotEmpty()
            .WithMessage("Branch name is required.")
            .MaximumLength(100)
            .WithMessage("Branch name cannot exceed 100 characters.");
    }
}
