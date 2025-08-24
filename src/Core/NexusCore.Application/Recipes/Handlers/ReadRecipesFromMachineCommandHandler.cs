using MediatR;
using Microsoft.Extensions.Logging;
using NexusCore.Application.Recipes.Commands;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Common;
using NexusCore.Domain.Repositories.Machines;
using NexusCore.Domain.Recipes.Events;
using NexusCore.Domain.Repositories.Recipes;
using NexusCore.Domain.Recipes.IntegrationEvents;
using NexusCore.Messaging.RabbitMQ.Abstractions;

namespace NexusCore.Application.Recipes.Handlers;

/// <summary>
/// Handler for reading recipes from a machine via RabbitMQ messaging.
/// </summary>
public sealed class ReadRecipesFromMachineCommandHandler 
    : IRequestHandler<ReadRecipesFromMachineCommand, Result<ReadRecipesFromMachineResponse>>
{
    private readonly ILogger<ReadRecipesFromMachineCommandHandler> _logger;
    private readonly IMachineReadOnlyRepository _machineRepository;
    private readonly IRecipeReadOnlyRepository _recipeRepository;
    private readonly IEventBus _eventBus;
    private readonly IDomainEventPublisher _domainEventPublisher;

    public ReadRecipesFromMachineCommandHandler(
        ILogger<ReadRecipesFromMachineCommandHandler> logger,
        IMachineReadOnlyRepository machineRepository,
        IRecipeReadOnlyRepository recipeRepository,
        IEventBus eventBus,
        IDomainEventPublisher domainEventPublisher)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _machineRepository = machineRepository ?? throw new ArgumentNullException(nameof(machineRepository));
        _recipeRepository = recipeRepository ?? throw new ArgumentNullException(nameof(recipeRepository));
        _eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
        _domainEventPublisher = domainEventPublisher ?? throw new ArgumentNullException(nameof(domainEventPublisher));
    }

    public async Task<Result<ReadRecipesFromMachineResponse>> Handle(
        ReadRecipesFromMachineCommand request, 
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Starting recipe reading operation from machine {MachineId} initiated by {InitiatedBy}",
                request.MachineId, request.InitiatedBy);

            var response = new ReadRecipesFromMachineResponse
            {
                MachineId = request.MachineId,
                InitiatedBy = request.InitiatedBy,
                InitiatedAt = DateTime.UtcNow
            };

            // Step 1: Verify machine exists and is active
            var machine = await _machineRepository.GetByIdAsync(request.MachineId);
            if (machine == null)
            {
                _logger.LogWarning("Machine {MachineId} not found", request.MachineId);
                return Result<ReadRecipesFromMachineResponse>.Error("Machine not found");
            }

            if (!machine.IsActive)
            {
                _logger.LogWarning("Machine {MachineId} is not active", request.MachineId);
                return Result<ReadRecipesFromMachineResponse>.Error("Machine is not active");
            }

            response.MachineSerialNumber = machine.SerialNumber;

            // Step 2: Publish domain event for recipe reading initiation
            var recipeReadingInitiatedEvent = new RecipeReadingFromMachineInitiatedEvent(
                request.MachineId,
                machine.SerialNumber,
                request.InitiatedBy,
                request.IncludeInactive);

            await _domainEventPublisher.PublishAsync(recipeReadingInitiatedEvent, cancellationToken);

            // Step 3: Send RabbitMQ message to request recipes from machine
            var machineRecipes = await RequestRecipesFromMachineAsync(
                machine.SerialNumber, 
                request.TimeoutSeconds, 
                request.IncludeInactive,
                cancellationToken);

            // Step 4: Map machine recipes and correlate with NexusCore recipes
            response.Recipes = await MapAndCorrelateRecipesAsync(machineRecipes, cancellationToken);

            // Step 5: Mark operation as successful
            response.Success = true;
            response.CompletedAt = DateTime.UtcNow;

            // Step 6: Publish domain event for successful completion
            var recipeReadingCompletedEvent = new RecipeReadingFromMachineCompletedEvent(
                request.MachineId,
                machine.SerialNumber,
                response.Recipes.Count,
                response.ActiveRecipesCount,
                request.InitiatedBy);

            await _domainEventPublisher.PublishAsync(recipeReadingCompletedEvent, cancellationToken);

            _logger.LogInformation("Successfully read {RecipeCount} recipes from machine {MachineSerialNumber}",
                response.Recipes.Count, machine.SerialNumber);

            return Result<ReadRecipesFromMachineResponse>.Success(response);
        }
        catch (TimeoutException ex)
        {
            _logger.LogError(ex, "Timeout occurred while reading recipes from machine {MachineId}", request.MachineId);
            return Result<ReadRecipesFromMachineResponse>.Error("Operation timed out while reading recipes from machine");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while reading recipes from machine {MachineId}", request.MachineId);
            return Result<ReadRecipesFromMachineResponse>.Error($"Failed to read recipes from machine: {ex.Message}");
        }
    }

    /// <summary>
    /// Sends a RabbitMQ message to request recipes from the machine and waits for response.
    /// </summary>
    private async Task<List<MachineRecipeDto>> RequestRecipesFromMachineAsync(
        string machineSerialNumber,
        int timeoutSeconds,
        bool includeInactive,
        CancellationToken cancellationToken)
    {
        var recipes = new List<MachineRecipeDto>();
        var correlationId = Guid.NewGuid().ToString();

        _logger.LogDebug("Requesting recipes from machine {MachineSerialNumber} with correlation ID {CorrelationId}",
            machineSerialNumber, correlationId);

        // Create request message
        var requestMessage = new
        {
            RequestId = correlationId,
            MachineSerialNumber = machineSerialNumber,
            IncludeInactive = includeInactive,
            RequestedAt = DateTime.UtcNow,
            RequestedBy = "NexusCore.Dashboard"
        };

        // Set up response handler
        var responseReceived = new TaskCompletionSource<bool>();
        
        // Subscribe to machine recipe responses
        await _eventBus.SubscribeAsync<MachineRecipeResponseIntegrationEvent>(async (responseEvent) =>
        {
            if (responseEvent.CorrelationId == correlationId)
            {
                try
                {
                    recipes.AddRange(responseEvent.Recipes);
                    responseReceived.SetResult(true);

                    _logger.LogDebug("Received {RecipeCount} recipes from machine {MachineSerialNumber}",
                        responseEvent.Recipes.Count, machineSerialNumber);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing recipe response from machine {MachineSerialNumber}",
                        machineSerialNumber);
                    responseReceived.SetException(ex);
                }
            }
        }, cancellationToken);

        // Publish request to machine
        var requestEvent = new MachineRecipeRequestIntegrationEvent(
            machineSerialNumber,
            correlationId,
            includeInactive);

        await _eventBus.PublishIntegrationEventAsync(requestEvent, cancellationToken);

        // Wait for response with timeout
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(TimeSpan.FromSeconds(timeoutSeconds));

        try
        {
            await responseReceived.Task.WaitAsync(timeoutCts.Token);
        }
        catch (OperationCanceledException) when (timeoutCts.Token.IsCancellationRequested)
        {
            _logger.LogWarning("Timeout waiting for recipe response from machine {MachineSerialNumber}",
                machineSerialNumber);
            throw new TimeoutException($"Timeout waiting for recipe response from machine {machineSerialNumber}");
        }

        return recipes;
    }

    /// <summary>
    /// Maps machine recipes and correlates them with existing NexusCore recipes.
    /// </summary>
    private async Task<List<MachineRecipeDto>> MapAndCorrelateRecipesAsync(
        List<MachineRecipeDto> machineRecipes,
        CancellationToken cancellationToken)
    {
        // Get all recipes from NexusCore database for correlation
        var nexusCoreRecipes = await _recipeRepository.GetAllAsync();
        var nexusCoreRecipeDict = nexusCoreRecipes.ToDictionary(r => r.Code, r => r);

        // Correlate machine recipes with NexusCore recipes
        foreach (var machineRecipe in machineRecipes)
        {
            if (nexusCoreRecipeDict.TryGetValue(machineRecipe.Code, out var nexusCoreRecipe))
            {
                machineRecipe.NexusCoreRecipeId = nexusCoreRecipe.Id;
            }
        }

        return machineRecipes;
    }
}


