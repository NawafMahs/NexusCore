using FluentValidation;
using System.Text.RegularExpressions;

namespace NexusCore.Application.Companies.Commands;

/// <summary>
/// Validator for the UpdateCompanyContactInfoCommand.
/// </summary>
public sealed class UpdateCompanyContactInfoCommandValidator : AbstractValidator<UpdateCompanyContactInfoCommand>
{
    public UpdateCompanyContactInfoCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Company ID is required.");

        // Name validation (only if provided)
        When(x => !string.IsNullOrWhiteSpace(x.Name), () =>
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Company name cannot be empty when provided.")
                .MaximumLength(100)
                .WithMessage("Company name cannot exceed 100 characters.");
        });

        // Address validation (only if provided)
        When(x => x.Address != null, () =>
        {
            RuleFor(x => x.Address)
                .MaximumLength(500)
                .WithMessage("Company address cannot exceed 500 characters.");
        });

        // Phone number validation (only if provided)
        When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber), () =>
        {
            RuleFor(x => x.PhoneNumber)
                .Matches(new Regex(@"^\+?\d{7,15}$"))
                .WithMessage("Phone number must be valid and contain 7 to 15 digits.");
        });

        // Email validation (only if provided)
        When(x => !string.IsNullOrWhiteSpace(x.Email), () =>
        {
            RuleFor(x => x.Email)
                .EmailAddress()
                .WithMessage("Email must be a valid email address.")
                .Must(email => !email.EndsWith("@example.com"))
                .WithMessage("Email domain '@example.com' is not allowed.")
                .MaximumLength(255)
                .WithMessage("Email cannot exceed 255 characters.");
        });

        // At least one field must be provided for update
        RuleFor(x => x)
            .Must(x => !string.IsNullOrWhiteSpace(x.Name) || 
                      x.Address != null || 
                      x.PhoneNumber != null || 
                      x.Email != null)
            .WithMessage("At least one contact information field (Name, Address, PhoneNumber, Email) must be provided for update.");
    }
}
