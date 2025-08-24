using FluentValidation;

namespace NexusCore.Application.Companies.Commands;

/// <summary>
/// Validator for the UpdateCompanyNameCommand.
/// </summary>
public sealed class UpdateCompanyNameCommandValidator : AbstractValidator<UpdateCompanyNameCommand>
{
    public UpdateCompanyNameCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Company ID is required.");

        RuleFor(x => x.Value)
            .NotEmpty()
            .WithMessage("Company name is required.")
            .MaximumLength(100)
            .WithMessage("Company name cannot exceed 100 characters.");
    }
}
