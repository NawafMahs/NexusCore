using MediatR;
using Microsoft.Extensions.Logging;
using NexusCore.Application.MachineTypes.Commands.DeleteMachineType;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Repositories.Machines;
using NexusCore.Utilities;

namespace NexusCore.Application.MachineTypes.Handlers.DeleteMachineType;

/// <summary>
/// Handler for processing DeleteMachineTypeCommand requests.
/// </summary>
internal class DeleteMachineTypeCommandHandler : IRequestHandler<DeleteMachineTypeCommand, Result>
{
    private readonly IMachineTypeWriteOnlyRepository _machineTypeRepository;
    private readonly IMachineTypeReadOnlyRepository _machineTypeReadRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DeleteMachineTypeCommandHandler> _logger;

    public DeleteMachineTypeCommandHandler(
        IMachineTypeWriteOnlyRepository machineTypeRepository,
        IMachineTypeReadOnlyRepository machineTypeReadRepository,
        IUnitOfWork unitOfWork,
        ILogger<DeleteMachineTypeCommandHandler> logger)
    {
        _machineTypeRepository = machineTypeRepository ?? throw new ArgumentNullException(nameof(machineTypeRepository));
        _machineTypeReadRepository = machineTypeReadRepository ?? throw new ArgumentNullException(nameof(machineTypeReadRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result> Handle(
        DeleteMachineTypeCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            // Get the existing machine type
            var machineType = await _machineTypeReadRepository.GetByIdAsync(request.Id);
            if (machineType is null)
            {
                return Result.NotFound($"Machine type with ID '{request.Id}' not found.");
            }

            // Check if the machine type is being used by any machines
            if (await _machineTypeRepository.IsUsedByMachinesAsync(request.Id))
            {
                return Result.Conflict($"Cannot delete machine type '{machineType.TypeName}' as it is being used by one or more machines.");
            }

            // Delete the machine type
            _machineTypeRepository.Remove(machineType);
            
            // Save changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            
            _logger.LogInformation("Machine type '{TypeName}' deleted successfully", machineType.TypeName);

            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete machine type with ID '{Id}'", request.Id);
            return Result.Error($"Failed to delete machine type: {ex.Message}");
        }
    }
}
