using Microsoft.Extensions.Logging;
using NexusCore.Application.Common.Interfaces;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Messaging.Models.Recipe;
using System.Text.Json;

namespace NexusCore.Infrastructure.Messaging.RabbitMQ;

/// <summary>
/// RabbitMQ implementation of recipe messaging service.
/// </summary>
public sealed class RabbitMQRecipeMessagingService : IRecipeMessagingService
{
    private readonly RabbitMQMachineService _rabbitMQService;
    private readonly ILogger<RabbitMQRecipeMessagingService> _logger;
    private readonly TimeSpan _timeoutDuration = TimeSpan.FromSeconds(30);

    /// <summary>
    /// Initializes a new instance of the <see cref="RabbitMQRecipeMessagingService"/> class.
    /// </summary>
    /// <param name="rabbitMQService">The RabbitMQ machine service.</param>
    /// <param name="logger">The logger.</param>
    public RabbitMQRecipeMessagingService(
        RabbitMQMachineService rabbitMQService,
        ILogger<RabbitMQRecipeMessagingService> logger)
    {
        _rabbitMQService = rabbitMQService ?? throw new ArgumentNullException(nameof(rabbitMQService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<Result<RecipeCreatedEventMessage>> SendCreateRecipeAsync(
        string machineId, 
        CreateRecipeEventMessage message, 
        string initiatedBy, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            var responseSemaphore = new SemaphoreSlim(0, 1);
            RecipeCreatedEventMessage? machineResponse = null;

            // Set up response consumer
            await _rabbitMQService.SetupRecipeResponseConsumerAsync(machineId, async (response) =>
            {
                try
                {
                    _logger.LogInformation("Received create response from machine {MachineId}", machineId);
                    var responseMessage = JsonSerializer.Deserialize<RecipeCreatedEventMessage>(response);
                    if (responseMessage != null && responseMessage.MessageId == message.MessageId)
                    {
                        machineResponse = responseMessage;
                        responseSemaphore.Release();
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing machine create response");
                }
            });

            // Send the command
            await _rabbitMQService.SendRecipeToMachineAsync(machineId, message, initiatedBy);

            // Wait for response with timeout
            using var timeoutCts = new CancellationTokenSource(_timeoutDuration);
            using var combinedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeoutCts.Token);

            await responseSemaphore.WaitAsync(combinedCts.Token);

            if (machineResponse == null)
            {
                return Result<RecipeCreatedEventMessage>.Error("No response received from machine");
            }

            return Result<RecipeCreatedEventMessage>.Success(machineResponse);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return Result<RecipeCreatedEventMessage>.Error("Operation was cancelled");
        }
        catch (OperationCanceledException)
        {
            return Result<RecipeCreatedEventMessage>.Error("Timeout waiting for machine response");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending create recipe to machine {MachineId}", machineId);
            return Result<RecipeCreatedEventMessage>.Error($"Error sending create recipe to machine: {ex.Message}");
        }
    }

    /// <inheritdoc />
    public async Task<Result<RecipeUpdatedEventMessage>> SendUpdateRecipeAsync(
        string machineId, 
        UpdateRecipeEventMessage message, 
        string initiatedBy, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            var responseSemaphore = new SemaphoreSlim(0, 1);
            RecipeUpdatedEventMessage? machineResponse = null;

            // Set up response consumer
            await _rabbitMQService.SetupRecipeResponseConsumerAsync(machineId, async (response) =>
            {
                try
                {
                    _logger.LogInformation("Received update response from machine {MachineId}", machineId);
                    var responseMessage = JsonSerializer.Deserialize<RecipeUpdatedEventMessage>(response);
                    if (responseMessage != null && responseMessage.MessageId == message.MessageId)
                    {
                        machineResponse = responseMessage;
                        responseSemaphore.Release();
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing machine update response");
                }
            });

            // Send the command
            await _rabbitMQService.SendRecipeToMachineAsync(machineId, message, initiatedBy);

            // Wait for response with timeout
            using var timeoutCts = new CancellationTokenSource(_timeoutDuration);
            using var combinedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeoutCts.Token);

            await responseSemaphore.WaitAsync(combinedCts.Token);

            if (machineResponse == null)
            {
                return Result<RecipeUpdatedEventMessage>.Error("No response received from machine");
            }

            return Result<RecipeUpdatedEventMessage>.Success(machineResponse);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return Result<RecipeUpdatedEventMessage>.Error("Operation was cancelled");
        }
        catch (OperationCanceledException)
        {
            return Result<RecipeUpdatedEventMessage>.Error("Timeout waiting for machine response");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending update recipe to machine {MachineId}", machineId);
            return Result<RecipeUpdatedEventMessage>.Error($"Error sending update recipe to machine: {ex.Message}");
        }
    }

    /// <inheritdoc />
    public async Task<Result<RecipeDeletedEventMessage>> SendDeleteRecipeAsync(
        string machineId, 
        DeleteRecipeEventMessage message, 
        string initiatedBy, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            var responseSemaphore = new SemaphoreSlim(0, 1);
            RecipeDeletedEventMessage? machineResponse = null;

            // Set up response consumer
            await _rabbitMQService.SetupRecipeResponseConsumerAsync(machineId, async (response) =>
            {
                try
                {
                    _logger.LogInformation("Received delete response from machine {MachineId}", machineId);
                    var responseMessage = JsonSerializer.Deserialize<RecipeDeletedEventMessage>(response);
                    if (responseMessage != null && responseMessage.MessageId == message.MessageId)
                    {
                        machineResponse = responseMessage;
                        responseSemaphore.Release();
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing machine delete response");
                }
            });

            // Send the command
            await _rabbitMQService.SendRecipeToMachineAsync(machineId, message, initiatedBy);

            // Wait for response with timeout
            using var timeoutCts = new CancellationTokenSource(_timeoutDuration);
            using var combinedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeoutCts.Token);

            await responseSemaphore.WaitAsync(combinedCts.Token);

            if (machineResponse == null)
            {
                return Result<RecipeDeletedEventMessage>.Error("No response received from machine");
            }

            return Result<RecipeDeletedEventMessage>.Success(machineResponse);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return Result<RecipeDeletedEventMessage>.Error("Operation was cancelled");
        }
        catch (OperationCanceledException)
        {
            return Result<RecipeDeletedEventMessage>.Error("Timeout waiting for machine response");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending delete recipe to machine {MachineId}", machineId);
            return Result<RecipeDeletedEventMessage>.Error($"Error sending delete recipe to machine: {ex.Message}");
        }
    }

    /// <inheritdoc />
    public async Task<Result<RecipeRetrievedEventMessage>> SendGetRecipeAsync(
        string machineId, 
        GetRecipeEventMessage message, 
        string initiatedBy, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            var responseSemaphore = new SemaphoreSlim(0, 1);
            RecipeRetrievedEventMessage? machineResponse = null;

            // Set up response consumer
            await _rabbitMQService.SetupRecipeResponseConsumerAsync(machineId, async (response) =>
            {
                try
                {
                    _logger.LogInformation("Received get recipe response from machine {MachineId}", machineId);
                    var responseMessage = JsonSerializer.Deserialize<RecipeRetrievedEventMessage>(response);
                    if (responseMessage != null && responseMessage.MessageId == message.MessageId)
                    {
                        machineResponse = responseMessage;
                        responseSemaphore.Release();
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing machine get recipe response");
                }
            });

            // Send the query
            await _rabbitMQService.SendRecipeToMachineAsync(machineId, message, initiatedBy);

            // Wait for response with timeout
            using var timeoutCts = new CancellationTokenSource(_timeoutDuration);
            using var combinedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeoutCts.Token);

            await responseSemaphore.WaitAsync(combinedCts.Token);

            if (machineResponse == null)
            {
                return Result<RecipeRetrievedEventMessage>.Error("No response received from machine");
            }

            return Result<RecipeRetrievedEventMessage>.Success(machineResponse);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return Result<RecipeRetrievedEventMessage>.Error("Operation was cancelled");
        }
        catch (OperationCanceledException)
        {
            return Result<RecipeRetrievedEventMessage>.Error("Timeout waiting for machine response");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending get recipe to machine {MachineId}", machineId);
            return Result<RecipeRetrievedEventMessage>.Error($"Error sending get recipe to machine: {ex.Message}");
        }
    }

    /// <inheritdoc />
    public async Task<Result<AllRecipesRetrievedEventMessage>> SendGetAllRecipesAsync(
        string machineId, 
        GetAllRecipesEventMessage message, 
        string initiatedBy, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            var responseSemaphore = new SemaphoreSlim(0, 1);
            AllRecipesRetrievedEventMessage? machineResponse = null;

            // Set up response consumer
            await _rabbitMQService.SetupRecipeResponseConsumerAsync(machineId, async (response) =>
            {
                try
                {
                    _logger.LogInformation("Received get all recipes response from machine {MachineId}", machineId);
                    var responseMessage = JsonSerializer.Deserialize<AllRecipesRetrievedEventMessage>(response);
                    if (responseMessage != null && responseMessage.MessageId == message.MessageId)
                    {
                        machineResponse = responseMessage;
                        responseSemaphore.Release();
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing machine get all recipes response");
                }
            });

            // Send the query
            await _rabbitMQService.SendRecipeToMachineAsync(machineId, message, initiatedBy);

            // Wait for response with timeout
            using var timeoutCts = new CancellationTokenSource(_timeoutDuration);
            using var combinedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeoutCts.Token);

            await responseSemaphore.WaitAsync(combinedCts.Token);

            if (machineResponse == null)
            {
                return Result<AllRecipesRetrievedEventMessage>.Error("No response received from machine");
            }

            return Result<AllRecipesRetrievedEventMessage>.Success(machineResponse);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return Result<AllRecipesRetrievedEventMessage>.Error("Operation was cancelled");
        }
        catch (OperationCanceledException)
        {
            return Result<AllRecipesRetrievedEventMessage>.Error("Timeout waiting for machine response");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending get all recipes to machine {MachineId}", machineId);
            return Result<AllRecipesRetrievedEventMessage>.Error($"Error sending get all recipes to machine: {ex.Message}");
        }
    }
}