using FluentValidation;
using MediatR;
using NexusCore.Application.Companies.Commands;
using NexusCore.Application.Extensions;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Repositories.Companies;

namespace NexusCore.Application.Companies.Handlers;

/// <summary>
/// Handler for processing UpdateCompanyNameCommand requests.
/// </summary>
internal class UpdateCompanyNameCommandHandler : IRequestHandler<UpdateCompanyNameCommand, Result>
{
    private readonly ICompanyWriteOnlyRepository _companyWriteOnlyRepository;
    private readonly ICompanyReadOnlyRepository _companyReadOnlyRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<UpdateCompanyNameCommand> _validator;

    public UpdateCompanyNameCommandHandler(
        ICompanyWriteOnlyRepository companyWriteOnlyRepository,
        ICompanyReadOnlyRepository companyReadOnlyRepository,
        IUnitOfWork unitOfWork,
        IValidator<UpdateCompanyNameCommand> validator)
    {
        _companyWriteOnlyRepository = companyWriteOnlyRepository ?? throw new ArgumentNullException(nameof(companyWriteOnlyRepository));
        _companyReadOnlyRepository = companyReadOnlyRepository ?? throw new ArgumentNullException(nameof(companyReadOnlyRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    public async Task<Result> Handle(UpdateCompanyNameCommand request, CancellationToken cancellationToken)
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

            // Check if the new name conflicts with another company
            var existingWithName = await _companyReadOnlyRepository.GetByNameAsync(request.Value);
            if (existingWithName != null && existingWithName.Id != request.Id)
            {
                return Result.Error($"Another company with the name '{request.Value}' already exists.");
            }

            // Update the company name
            await _companyWriteOnlyRepository.UpdateNameAsync(request.Id, request.Value);

            // Save changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.SuccessWithMessage("Company name updated successfully.");
        }
        catch (Exception ex)
        {
            return Result.Error($"Failed to update company name: {ex.Message}");
        }
    }
}
