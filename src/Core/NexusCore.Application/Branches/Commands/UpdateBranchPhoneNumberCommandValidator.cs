using FluentValidation;
using System.Text.RegularExpressions;

namespace NexusCore.Application.Branches.Commands;

/// <summary>
/// Validator for the UpdateBranchPhoneNumberCommand.
/// </summary>
public sealed class UpdateBranchPhoneNumberCommandValidator : AbstractValidator<UpdateBranchPhoneNumberCommand>
{
    public UpdateBranchPhoneNumberCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Branch ID is required.");

        RuleFor(x => x.Value)
            .NotEmpty()
            .WithMessage("Phone number is required.")
            .Matches(new Regex(@"^\+?\d{7,15}$"))
            .WithMessage("Phone number must be valid and contain 7 to 15 digits.");
    }
}
