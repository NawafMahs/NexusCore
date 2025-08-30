using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Messaging.Models.Recipe;

namespace NexusCore.Application.Common.Interfaces;

/// <summary>
/// Interface for Recipe-specific machine messaging operations.
/// Provides abstraction for sending recipe commands and receiving responses from machines.
/// </summary>
public interface IRecipeMessagingService
{
    /// <summary>
    /// Sends a create recipe command to a machine and waits for response.
    /// </summary>
    /// <param name="machineId">The machine identifier.</param>
    /// <param name="message">The create recipe message.</param>
    /// <param name="initiatedBy">Who initiated the command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Result containing the machine response.</returns>
    Task<Result<RecipeCreatedEventMessage>> SendCreateRecipeAsync(
        string machineId, 
        CreateRecipeEventMessage message, 
        string initiatedBy, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends an update recipe command to a machine and waits for response.
    /// </summary>
    /// <param name="machineId">The machine identifier.</param>
    /// <param name="message">The update recipe message.</param>
    /// <param name="initiatedBy">Who initiated the command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Result containing the machine response.</returns>
    Task<Result<RecipeUpdatedEventMessage>> SendUpdateRecipeAsync(
        string machineId, 
        UpdateRecipeEventMessage message, 
        string initiatedBy, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a delete recipe command to a machine and waits for response.
    /// </summary>
    /// <param name="machineId">The machine identifier.</param>
    /// <param name="message">The delete recipe message.</param>
    /// <param name="initiatedBy">Who initiated the command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Result containing the machine response.</returns>
    Task<Result<RecipeDeletedEventMessage>> SendDeleteRecipeAsync(
        string machineId, 
        DeleteRecipeEventMessage message, 
        string initiatedBy, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a get recipe query to a machine and waits for response.
    /// </summary>
    /// <param name="machineId">The machine identifier.</param>
    /// <param name="message">The get recipe message.</param>
    /// <param name="initiatedBy">Who initiated the query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Result containing the machine response.</returns>
    Task<Result<RecipeRetrievedEventMessage>> SendGetRecipeAsync(
        string machineId, 
        GetRecipeEventMessage message, 
        string initiatedBy, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a get all recipes query to a machine and waits for response.
    /// </summary>
    /// <param name="machineId">The machine identifier.</param>
    /// <param name="message">The get all recipes message.</param>
    /// <param name="initiatedBy">Who initiated the query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Result containing the machine response.</returns>
    Task<Result<AllRecipesRetrievedEventMessage>> SendGetAllRecipesAsync(
        string machineId, 
        GetAllRecipesEventMessage message, 
        string initiatedBy, 
        CancellationToken cancellationToken = default);
}