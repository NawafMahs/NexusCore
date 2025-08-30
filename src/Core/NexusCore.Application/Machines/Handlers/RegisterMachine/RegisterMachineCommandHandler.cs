using MediatR;
using Microsoft.Extensions.Logging;
using NexusCore.Application.Machines.Commands.RegisterMachine;
using NexusCore.Application.Machines.Responses;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Companies.Entities;
using NexusCore.Domain.Machines.Entities;
using NexusCore.Domain.Repositories.Branches;
using NexusCore.Domain.Repositories.Machines;
using NexusCore.Utilities;

namespace NexusCore.Application.Machines.Handlers.RegisterMachine;

/// <summary>
/// Handler for processing RegisterMachineCommand requests.
/// </summary>
internal class RegisterMachineCommandHandler : IRequestHandler<RegisterMachineCommand, Result<RegisterMachineResponse>>
{
    private readonly IMachineWriteOnlyRepository _machineRepository;
    private readonly IBranchReadOnlyRepository _branchRepository;
    private readonly IMachineTypeReadOnlyRepository _machineTypeRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<RegisterMachineCommandHandler> _logger;

    public RegisterMachineCommandHandler(
        IMachineWriteOnlyRepository machineRepository,
        IBranchReadOnlyRepository branchRepository,
        IMachineTypeReadOnlyRepository machineTypeRepository,
        IUnitOfWork unitOfWork,
        ILogger<RegisterMachineCommandHandler> logger)
    {
        _machineRepository = machineRepository ?? throw new ArgumentNullException(nameof(machineRepository));
        _branchRepository = branchRepository ?? throw new ArgumentNullException(nameof(branchRepository));
        _machineTypeRepository = machineTypeRepository ?? throw new ArgumentNullException(nameof(machineTypeRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<RegisterMachineResponse>> Handle(
        RegisterMachineCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            // Validate that the branch exists
            var branch = await _branchRepository.GetByIdAsync(request.BranchId);
            if (branch == null)
            {
                return Result<RegisterMachineResponse>.Error($"Branch with ID '{request.BranchId}' not found.");
            }

                               // Validate that the machine type exists
                   var machineType = await _machineTypeRepository.GetByIdAsync(request.MachineTypeRef);
                   if (machineType == null)
                   {
                       return Result<RegisterMachineResponse>.Error($"Machine type with ID '{request.MachineTypeRef}' not found.");
                   }

            // Check if a machine with the same serial number already exists
            if (await _machineRepository.ExistsBySerialNumberAsync(request.SerialNumber))
            {
                return Result<RegisterMachineResponse>.Error($"A machine with serial number '{request.SerialNumber}' already exists.");
            }

            // Create new machine using the domain constructor
            var machine = new Machine(
                request.Name,
                request.SerialNumber,
                request.ModelNumber,
                branch,
                machineType);

            // Set additional properties
            if (request.InstallationDate.HasValue)
            {
                machine.SetInstallationDate(request.InstallationDate.Value);
            }

            // Add to repository
            _machineRepository.Add(machine);
            
            // Save changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            
            _logger.LogInformation("Machine '{MachineName}' with serial number '{SerialNumber}' registered successfully", 
                request.Name, request.SerialNumber);

            // Return the response
            return Result<RegisterMachineResponse>.Success(
                new RegisterMachineResponse(machine.Id.ToString()), 
                Resources.SuccessMessages.Created);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to register machine '{MachineName}' with serial number '{SerialNumber}'", 
                request.Name, request.SerialNumber);
            return Result<RegisterMachineResponse>.Error($"Failed to register machine: {ex.Message}");
        }
    }
}
