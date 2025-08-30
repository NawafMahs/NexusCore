using FluentValidation;
using MediatR;
using NexusCore.Application.Branches.Commands;
using NexusCore.Application.Branches.Responses;
using NexusCore.Application.Extensions;
using NexusCore.Application.Services.Interfaces.Branches;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Companies.Entities;
using NexusCore.Domain.Repositories.Branches;
using NexusCore.Domain.Repositories.Companies;
using NexusCore.Utilities;

namespace NexusCore.Application.Branches.Handlers;

internal class CreateBranchCommandHandler : IRequestHandler<CreateBranchCommand, Result<CreatedBranchResponse>>
{
    private readonly IBranchWriteOnlyRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateBranchCommand> _validator;
    private readonly IBrancheCreateService _service;
    private readonly ICompanyReadOnlyRepository _companyRepository;

    public CreateBranchCommandHandler(
        IBranchWriteOnlyRepository repository,
        IUnitOfWork unitOfWork,
        IValidator<CreateBranchCommand> validator,
        IBrancheCreateService service,
        ICompanyReadOnlyRepository companyRepository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _companyRepository = companyRepository ?? throw new ArgumentNullException(nameof(companyRepository));
    }

    public async Task<Result<CreatedBranchResponse>> Handle(CreateBranchCommand request, CancellationToken cancellationToken)
    {
        // Validate request
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Result<CreatedBranchResponse>.Invalid(validationResult.AsErrors());
        }

        try
        {
            // Create a branch request using the factory method
            var branchRequest = Branch.CreateWithCompanyId(
                request.Name,
                request.Address,
                request.PhoneNumber,
                request.Email,
                request.CompanyId);

            // Fetch the company
            var company = await _companyRepository.GetByIdAsync(request.CompanyId);
            if (company == null)
            {
                return Result<CreatedBranchResponse>.Error($"Company with ID {request.CompanyId} not found.");
            }

            // Complete the branch creation with the company
            var branch = branchRequest.WithCompany(company);

            // Add to repository
            _repository.Add(branch);

            // Save changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<CreatedBranchResponse>.Success(new CreatedBranchResponse(branch.Id), Resources.SuccessMessages.Created);
        }
        catch (Exception ex)
        {
            return Result<CreatedBranchResponse>.Error($"Failed to create branch: {ex.Message}");
        }
    }
}