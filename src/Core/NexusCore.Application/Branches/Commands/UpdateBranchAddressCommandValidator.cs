using FluentValidation;

namespace NexusCore.Application.Branches.Commands;

/// <summary>
/// Validator for the UpdateBranchAddressCommand.
/// </summary>
public sealed class UpdateBranchAddressCommandValidator : AbstractValidator<UpdateBranchAddressCommand>
{
    public UpdateBranchAddressCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Branch ID is required.");

        RuleFor(x => x.Value)
            .MaximumLength(500)
            .WithMessage("Branch address cannot exceed 500 characters.");
    }
}
