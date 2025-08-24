using FluentValidation;

namespace NexusCore.Application.Branches.Commands;

/// <summary>
/// Validator for the UpdateBranchStatusCommand.
/// </summary>
public sealed class UpdateBranchStatusCommandValidator : AbstractValidator<UpdateBranchStatusCommand>
{
    public UpdateBranchStatusCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Branch ID is required.");

        // Note: Value is bool, so no additional validation needed beyond the type constraint
    }
}
