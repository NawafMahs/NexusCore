using FluentValidation;
using System.Text.RegularExpressions;

namespace NexusCore.Application.Companies.Commands;

/// <summary>
/// Validator for the UpdateCompanyPhoneNumberCommand.
/// </summary>
public sealed class UpdateCompanyPhoneNumberCommandValidator : AbstractValidator<UpdateCompanyPhoneNumberCommand>
{
    public UpdateCompanyPhoneNumberCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Company ID is required.");

        RuleFor(x => x.Value)
            .NotEmpty()
            .WithMessage("Phone number is required.")
            .Matches(new Regex(@"^\+?\d{7,15}$"))
            .WithMessage("Phone number must be valid and contain 7 to 15 digits.");
    }
}
