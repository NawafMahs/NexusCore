using FluentValidation;
using MediatR;
using NexusCore.Application.Companies.Commands;
using NexusCore.Application.Extensions;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Companies.Entities;
using NexusCore.Domain.Repositories.Companies;
using NexusCore.Utilities;

namespace NexusCore.Application.Companies.Handlers;

/// <summary>
/// Handler for processing CreateCompanyCommand requests.
/// </summary>
internal class CreateCompanyCommandHandler : IRequestHandler<CreateCompanyCommand, Result<Guid>>
{
    private readonly ICompanyWriteOnlyRepository _repository;
    private readonly ICompanyReadOnlyRepository _readRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateCompanyCommand> _validator;

    public CreateCompanyCommandHandler(
        ICompanyWriteOnlyRepository repository,
        ICompanyReadOnlyRepository readRepository,
        IUnitOfWork unitOfWork,
        IValidator<CreateCompanyCommand> validator)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _readRepository = readRepository ?? throw new ArgumentNullException(nameof(readRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    public async Task<Result<Guid>> Handle(CreateCompanyCommand request, CancellationToken cancellationToken)
    {
        // Validate request
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Result<Guid>.Invalid(validationResult.AsErrors());
        }

        try
        {
            // Check if a company with the same name already exists
            if (await _readRepository.ExistsByNameAsync(request.Name))
            {
                return Result<Guid>.Error($"A company with the name '{request.Name}' already exists.");
            }

            // Create new company using the factory method
            var company = Company.Create(
                request.Name,
                request.Address,
                request.PhoneNumber,
                request.Email);

            // Add to repository
            _repository.Add(company);
            
            // Save changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            
            // Return the new company's ID
            return Result<Guid>.Success(company.Id, Resources.SuccessMessages.Created);
        }
        catch (Exception ex)
        {
            return Result<Guid>.Error($"Failed to create company: {ex.Message}");
        }
    }
}