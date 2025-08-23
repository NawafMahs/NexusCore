using FluentValidation;

namespace NexusCore.Application.Branches.Commands;

public sealed class CreateBranchCommandValidator : AbstractValidator<CreateBranchCommand>
{
    public CreateBranchCommandValidator()
    {
        // Name: Required, max 100 characters
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Branch name is required.")
            .MaximumLength(100).WithMessage("Branch name cannot exceed 100 characters.");

        // Address: Required, max 200 characters
        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Address is required.")
            .MaximumLength(200).WithMessage("Address cannot exceed 200 characters.");

        // PhoneNumber: Required, must match a phone pattern
        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.")
            .Matches(@"^\+?\d{7,15}$") // allows optional '+' and 7-15 digits
            .WithMessage("Phone number must be valid and contain 7 to 15 digits.");

        // Email: Required, must be a valid email
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email must be a valid email address.");

        // CompanyId: Required, cannot be empty GUID
        RuleFor(x => x.CompanyId)
            .NotEmpty().WithMessage("Company ID is required.")
            .Must(id => id != Guid.Empty).WithMessage("Company ID cannot be empty.");

        // Optional: Combine multiple rules for professional touch
        RuleFor(x => x).Custom((command, context) =>
        {
            if (!string.IsNullOrWhiteSpace(command.Email) && command.Email.EndsWith("@example.com"))
            {
                context.AddFailure("Email domain '@example.com' is not allowed.");
            }
        });
    }
}