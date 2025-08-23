using FluentValidation;

namespace NexusCore.Application.Companies.Commands;

/// <summary>
/// Validator for <see cref="DeleteCompanyCommand"/>.
/// </summary>
public sealed class DeleteCompanyCommandValidator : AbstractValidator<DeleteCompanyCommand>
{
    public DeleteCompanyCommandValidator()
    {
        // ID: Required, cannot be empty GUID
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Company ID is required.")
            .Must(id => id != Guid.Empty).WithMessage("Company ID cannot be empty.");
    }
}
