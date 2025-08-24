using FluentValidation;
using MediatR;
using NexusCore.Application.Companies.Commands;
using NexusCore.Application.Extensions;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Repositories.Companies;

namespace NexusCore.Application.Companies.Handlers;

/// <summary>
/// Handler for processing UpdateCompanyContactInfoCommand requests.
/// </summary>
internal class UpdateCompanyContactInfoCommandHandler : IRequestHandler<UpdateCompanyContactInfoCommand, Result>
{
    private readonly ICompanyWriteOnlyRepository _companyWriteOnlyRepository;
    private readonly ICompanyReadOnlyRepository _companyReadOnlyRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<UpdateCompanyContactInfoCommand> _validator;

    public UpdateCompanyContactInfoCommandHandler(
        ICompanyWriteOnlyRepository companyWriteOnlyRepository,
        ICompanyReadOnlyRepository companyReadOnlyRepository,
        IUnitOfWork unitOfWork,
        IValidator<UpdateCompanyContactInfoCommand> validator)
    {
        _companyWriteOnlyRepository = companyWriteOnlyRepository ?? throw new ArgumentNullException(nameof(companyWriteOnlyRepository));
        _companyReadOnlyRepository = companyReadOnlyRepository ?? throw new ArgumentNullException(nameof(companyReadOnlyRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    public async Task<Result> Handle(UpdateCompanyContactInfoCommand request, CancellationToken cancellationToken)
    {
        // Validate request
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Result.Invalid(validationResult.AsErrors());
        }

        try
        {
            // Verify company exists
            if (!await _companyReadOnlyRepository.AnyAsync(request.Id))
            {
                return Result.NotFound($"Company with ID {request.Id} not found.");
            }

            // Check if the new name conflicts with another company (if name is being updated)
            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var existingWithName = await _companyReadOnlyRepository.GetByNameAsync(request.Name);
                if (existingWithName != null && existingWithName.Id != request.Id)
                {
                    return Result.Error($"Another company with the name '{request.Name}' already exists.");
                }
            }

            // Update only the provided properties
            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                await _companyWriteOnlyRepository.UpdateNameAsync(request.Id, request.Name);
            }

            if (request.Address != null)
            {
                await _companyWriteOnlyRepository.UpdateAddressAsync(request.Id, request.Address);
            }

            if (request.PhoneNumber != null)
            {
                await _companyWriteOnlyRepository.UpdatePhoneNumberAsync(request.Id, request.PhoneNumber);
            }

            if (request.Email != null)
            {
                await _companyWriteOnlyRepository.UpdateEmailAsync(request.Id, request.Email);
            }

            // Save changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.SuccessWithMessage("Company contact information updated successfully.");
        }
        catch (Exception ex)
        {
            return Result.Error($"Failed to update company contact information: {ex.Message}");
        }
    }
}
