using FluentValidation;
using MediatR;
using NexusCore.Application.Companies.Commands;
using NexusCore.Application.Extensions;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Repositories.Companies;
using NexusCore.Utilities;

namespace NexusCore.Application.Companies.Handlers;

/// <summary>
/// Handler for processing UpdateCompanyCommand requests.
/// </summary>
internal class UpdateCompanyCommandHandler : IRequestHandler<UpdateCompanyCommand, Result<Guid>>
{
    private readonly ICompanyWriteOnlyRepository _companyWriteOnlyRepository;
    private readonly ICompanyReadOnlyRepository _companyReadOnlyRepository;
    private readonly ICompanyReadOnlyRepository _readRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<UpdateCompanyCommand> _validator;

    public UpdateCompanyCommandHandler(
        ICompanyWriteOnlyRepository companyWriteOnlyRepository,
        ICompanyReadOnlyRepository companyReadOnlyRepository,
        ICompanyReadOnlyRepository readRepository,
        IUnitOfWork unitOfWork,
        IValidator<UpdateCompanyCommand> validator)
    {
        _companyWriteOnlyRepository = companyWriteOnlyRepository ?? throw new ArgumentNullException(nameof(companyWriteOnlyRepository));
        _companyReadOnlyRepository = companyReadOnlyRepository ?? throw new ArgumentNullException(nameof(companyReadOnlyRepository));
        _readRepository = readRepository ?? throw new ArgumentNullException(nameof(readRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    public async Task<Result<Guid>> Handle(UpdateCompanyCommand request, CancellationToken cancellationToken)
    {
        // Validate request
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Result<Guid>.Invalid(validationResult.AsErrors());
        }

        try
        {
            // Verify company exists
            if (!await _companyReadOnlyRepository.AnyAsync(request.Id))
            {
                return Result<Guid>.Error($"Company with ID {request.Id} not found.");
            }

            // Check if the new name conflicts with another company
            var existingWithName = await _readRepository.GetByNameAsync(request.Name);
            if (existingWithName != null && existingWithName.Id != request.Id)
            {
                return Result<Guid>.Error($"Another company with the name '{request.Name}' already exists.");
            }

            // Update company properties
            await _companyWriteOnlyRepository.UpdateNameAsync(request.Id, request.Name);
            await _companyWriteOnlyRepository.UpdateAddressAsync(request.Id, request.Address);
            await _companyWriteOnlyRepository.UpdatePhoneNumberAsync(request.Id, request.PhoneNumber);
            await _companyWriteOnlyRepository.UpdateEmailAsync(request.Id, request.Email);

            // Save changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(request.Id, Resources.SuccessMessages.Updated);
        }
        catch (Exception ex)
        {
            return Result<Guid>.Error($"Failed to update company: {ex.Message}");
        }
    }
}
