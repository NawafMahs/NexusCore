using FluentValidation;

namespace NexusCore.Application.Branches.Commands;

/// <summary>
/// Validator for the UpdateBranchEmailCommand.
/// </summary>
public sealed class UpdateBranchEmailCommandValidator : AbstractValidator<UpdateBranchEmailCommand>
{
    public UpdateBranchEmailCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Branch ID is required.");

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
