using FluentValidation;
using MediatR;
using NexusCore.Application.Branches.Commands;
using NexusCore.Application.Extensions;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Repositories.Branches;
using NexusCore.Utilities;

namespace NexusCore.Application.Branches.Handlers;

/// <summary>
/// Handler for the <see cref="DeleteBranchCommand"/> to delete a branch.
/// </summary>
internal class DeleteBranchCommandHandler : IRequestHandler<DeleteBranchCommand, Result<bool>>
{
    private readonly IBranchWriteOnlyRepository _writeRepository;
    private readonly IBranchReadOnlyRepository _readRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<DeleteBranchCommand> _validator;

    public DeleteBranchCommandHandler(
        IBranchWriteOnlyRepository writeRepository,
        IBranchReadOnlyRepository readRepository,
        IUnitOfWork unitOfWork,
        IValidator<DeleteBranchCommand> validator)
    {
        _writeRepository = writeRepository ?? throw new ArgumentNullException(nameof(writeRepository));
        _readRepository = readRepository ?? throw new ArgumentNullException(nameof(readRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    public async Task<Result<bool>> Handle(DeleteBranchCommand request, CancellationToken cancellationToken)
    {
        // Validate request
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Result<bool>.Invalid(validationResult.AsErrors());
        }

        try
        {
            // Verify branch exists
            if (!await _readRepository.AnyAsync(request.Id))
            {
                return Result<bool>.Error($"Branch with ID {request.Id} not found.");
            }

            // First deactivate the branch - this is a soft delete approach
            await _writeRepository.IsActiveAsync(request.Id, false);
            
            // For a hard delete, you would use:
            // await _repository.RemoveByIdAsync(request.Id);

            // Save changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true, Resources.SuccessMessages.Deleted);
        }
        catch (Exception ex)
        {
            return Result<bool>.Error($"Failed to delete branch: {ex.Message}");
        }
    }
}