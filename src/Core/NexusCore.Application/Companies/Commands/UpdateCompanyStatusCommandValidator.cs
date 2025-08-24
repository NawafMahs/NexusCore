using FluentValidation;

namespace NexusCore.Application.Companies.Commands;

/// <summary>
/// Validator for the UpdateCompanyStatusCommand.
/// </summary>
public sealed class UpdateCompanyStatusCommandValidator : AbstractValidator<UpdateCompanyStatusCommand>
{
    public UpdateCompanyStatusCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Company ID is required.");

        // Note: Value is bool, so no additional validation needed beyond the type constraint
    }
}
