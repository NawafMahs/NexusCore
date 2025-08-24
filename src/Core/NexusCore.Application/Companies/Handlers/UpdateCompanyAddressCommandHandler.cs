using FluentValidation;
using MediatR;
using NexusCore.Application.Companies.Commands;
using NexusCore.Application.Extensions;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Repositories.Companies;

namespace NexusCore.Application.Companies.Handlers;

/// <summary>
/// Handler for processing UpdateCompanyAddressCommand requests.
/// </summary>
internal class UpdateCompanyAddressCommandHandler : IRequestHandler<UpdateCompanyAddressCommand, Result>
{
    private readonly ICompanyWriteOnlyRepository _companyWriteOnlyRepository;
    private readonly ICompanyReadOnlyRepository _companyReadOnlyRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<UpdateCompanyAddressCommand> _validator;

    public UpdateCompanyAddressCommandHandler(
        ICompanyWriteOnlyRepository companyWriteOnlyRepository,
        ICompanyReadOnlyRepository companyReadOnlyRepository,
        IUnitOfWork unitOfWork,
        IValidator<UpdateCompanyAddressCommand> validator)
    {
        _companyWriteOnlyRepository = companyWriteOnlyRepository ?? throw new ArgumentNullException(nameof(companyWriteOnlyRepository));
        _companyReadOnlyRepository = companyReadOnlyRepository ?? throw new ArgumentNullException(nameof(companyReadOnlyRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    public async Task<Result> Handle(UpdateCompanyAddressCommand request, CancellationToken cancellationToken)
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

            // Update the company address
            await _companyWriteOnlyRepository.UpdateAddressAsync(request.Id, request.Value);

            // Save changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.SuccessWithMessage("Company address updated successfully.");
        }
        catch (Exception ex)
        {
            return Result.Error($"Failed to update company address: {ex.Message}");
        }
    }
}
