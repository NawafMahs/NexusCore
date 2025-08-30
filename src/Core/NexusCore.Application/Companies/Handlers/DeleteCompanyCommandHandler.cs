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
/// Handler for processing DeleteCompanyCommand requests.
/// </summary>
internal class DeleteCompanyCommandHandler : IRequestHandler<DeleteCompanyCommand, Result<bool>>
{
    private readonly ICompanyWriteOnlyRepository _repository;
    private readonly ICompanyReadOnlyRepository _readRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<DeleteCompanyCommand> _validator;

    public DeleteCompanyCommandHandler(
        ICompanyWriteOnlyRepository repository,
        ICompanyReadOnlyRepository readRepository,
        IUnitOfWork unitOfWork,
        IValidator<DeleteCompanyCommand> validator)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _readRepository = readRepository ?? throw new ArgumentNullException(nameof(readRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    public async Task<Result<bool>> Handle(DeleteCompanyCommand request, CancellationToken cancellationToken)
    {
        // Validate request
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Result<bool>.Invalid(validationResult.AsErrors());
        }

        try
        {
            // Verify company exists
            var company = await _readRepository.GetByIdAsync(request.Id);
            if (company == null)
            {
                return Result<bool>.Error($"Company with ID {request.Id} not found.");
            }

            // Check if company has active branches
            if (company.Branches.Any(b => b.IsActive))
            {
                return Result<bool>.Error("Cannot delete a company with active branches. Deactivate or reassign all branches first.");
            }

            // Soft delete (deactivate) the company
            await _repository.IsActiveAsync(request.Id, false);
            
            // For a hard delete, you would use:
            // await _repository.RemoveByIdAsync(request.Id);

            // Save changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true, Resources.SuccessMessages.Deleted);
        }
        catch (Exception ex)
        {
            return Result<bool>.Error($"Failed to delete company: {ex.Message}");
        }
    }
}
