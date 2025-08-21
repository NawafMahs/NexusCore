using Microsoft.Extensions.Logging;
using NexusCore.Application.Common.Interfaces;
using NexusCore.Core.SharedKernel;
using NexusCore.Utilities;

namespace NexusCore.Application.MTI.Commands.ConnectMachine;

/// <summary>
/// Handler for connecting to a machine via MTI.
/// </summary>
public sealed class ConnectMachineCommandHandler : ICommandHandler<ConnectMachineCommand>
{
    private readonly IMTIService _mtiService;
    private readonly ILogger<ConnectMachineCommandHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="ConnectMachineCommandHandler"/> class.
    /// </summary>
    /// <param name="mtiService">The MTI service.</param>
    /// <param name="logger">The logger.</param>
    public ConnectMachineCommandHandler(
        IMTIService mtiService,
        ILogger<ConnectMachineCommandHandler> logger)
    {
        _mtiService = mtiService ?? throw new ArgumentNullException(nameof(mtiService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<Result> Handle(ConnectMachineCommand request, CancellationToken cancellationToken)
    {
        try
        {
          

            var result = await _mtiService.ConnectAsync(request.MachineId, cancellationToken);

            if (result.IsSuccess)
            {
                _logger.LogInformation(LogMessages.MachineRegistration.ConnectionCompleted, request.MachineId);
            }
           

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, LogMessages.MachineRegistration.ConnectionFailed, request.MachineId);
            return Result.Conflict($"An error occurred while connecting to machine {request.MachineId}.");
        }
    }
}
