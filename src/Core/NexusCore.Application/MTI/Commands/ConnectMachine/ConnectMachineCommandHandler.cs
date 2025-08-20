using Microsoft.Extensions.Logging;
using NexusCore.Application.Common.Interfaces;
using NexusCore.Core.Common;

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
            var connectionParams = new MTIConnectionParameters
            {
                ConnectionType = request.ConnectionType,
                Host = request.Host,
                Port = request.Port,
                SerialPort = request.SerialPort,
                BaudRate = request.BaudRate,
                Parity = request.Parity,
                StopBits = request.StopBits,
                DataBits = request.DataBits,
                TimeoutMs = request.TimeoutMs,
                RetryCount = request.RetryCount,
                SlaveId = request.SlaveId
            };

            var result = await _mtiService.ConnectAsync(request.MachineId, connectionParams, cancellationToken);

            if (result.IsSuccess)
            {
                _logger.LogInformation("Successfully connected to machine {MachineId} via {ConnectionType}",
                    request.MachineId, request.ConnectionType);
            }
            else
            {
                _logger.LogWarning("Failed to connect to machine {MachineId}: {Error}",
                    request.MachineId, result.Error.Message);
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error connecting to machine {MachineId}", request.MachineId);
            return Result.Failure(Error.InternalServerError($"An error occurred while connecting to machine {request.MachineId}."));
        }
    }
}
