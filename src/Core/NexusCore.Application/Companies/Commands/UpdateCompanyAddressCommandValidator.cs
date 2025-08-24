using FluentValidation;

namespace NexusCore.Application.Companies.Commands;

/// <summary>
/// Validator for the UpdateCompanyAddressCommand.
/// </summary>
public sealed class UpdateCompanyAddressCommandValidator : AbstractValidator<UpdateCompanyAddressCommand>
{
    public UpdateCompanyAddressCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Company ID is required.");

        RuleFor(x => x.Value)
            .MaximumLength(500)
            .WithMessage("Company address cannot exceed 500 characters.");
    }
}
