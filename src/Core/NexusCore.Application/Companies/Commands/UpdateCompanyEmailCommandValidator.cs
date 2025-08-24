using FluentValidation;

namespace NexusCore.Application.Companies.Commands;

/// <summary>
/// Validator for the UpdateCompanyEmailCommand.
/// </summary>
public sealed class UpdateCompanyEmailCommandValidator : AbstractValidator<UpdateCompanyEmailCommand>
{
    public UpdateCompanyEmailCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Company ID is required.");

        RuleFor(x => x.Value)
            .NotEmpty()
            .WithMessage("Email is required.")
            .EmailAddress()
            .WithMessage("Email must be a valid email address.")
            .Must(email => !email.EndsWith("@example.com"))
            .WithMessage("Email domain '@example.com' is not allowed.")
            .MaximumLength(255)
            .WithMessage("Email cannot exceed 255 characters.");
    }
}
