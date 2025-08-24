using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Common;

namespace NexusCore.Infrastructure.Data;

/// <summary>
/// Enhanced Unit of Work implementation that dispatches domain events before saving changes.
/// This ensures domain events are published as part of the same transaction.
/// </summary>
public class UnitOfWorkWithDomainEvents : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private readonly IMediator _mediator;
    private readonly ILogger<UnitOfWorkWithDomainEvents> _logger;
    private IDbContextTransaction? _transaction;
    private bool _disposed;

    public UnitOfWorkWithDomainEvents(
        ApplicationDbContext context,
        IMediator mediator,
        ILogger<UnitOfWorkWithDomainEvents> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            // Dispatch domain events before saving changes
            await DispatchDomainEventsAsync(cancellationToken);

            // Save changes to database
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogDebug("Successfully saved changes to database");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while saving changes to database");
            throw;
        }
    }

    /// <inheritdoc />
    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
            throw new InvalidOperationException("A transaction is already in progress.");

        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is null)
            throw new InvalidOperationException("No active transaction to commit.");

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            await _transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await RollbackTransactionAsync(cancellationToken);
            throw;
        }
        finally
        {
            await DisposeTransactionAsync();
        }
    }

    /// <inheritdoc />
    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is null) return;

        try
        {
            await _transaction.RollbackAsync(cancellationToken);
        }
        finally
        {
            await DisposeTransactionAsync();
        }
    }

    /// <summary>
    /// Dispatches domain events from all aggregate roots that have pending events.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    private async Task DispatchDomainEventsAsync(CancellationToken cancellationToken)
    {
        // Get all entities that inherit from AggregateRoot and have domain events
        var domainEntities = _context.ChangeTracker
            .Entries<AggregateRoot>()
            .Where(x => x.Entity.DomainEvents?.Any() == true)
            .ToList();

        if (!domainEntities.Any())
        {
            _logger.LogDebug("No domain events to dispatch");
            return;
        }

        // Extract all domain events
        var domainEvents = domainEntities
            .SelectMany(x => x.Entity.DomainEvents)
            .ToList();

        _logger.LogDebug("Dispatching {EventCount} domain events", domainEvents.Count);

        // Clear domain events from entities before dispatching
        // This prevents infinite loops and ensures events are only dispatched once
        domainEntities.ForEach(entity => entity.Entity.ClearDomainEvents());

        // Dispatch each domain event
        foreach (var domainEvent in domainEvents)
        {
            try
            {
                _logger.LogDebug("Dispatching domain event {EventType} for aggregate {AggregateId}",
                    domainEvent.EventType, domainEvent.AggregateId);

                await _mediator.Publish(domainEvent, cancellationToken);

                _logger.LogDebug("Successfully dispatched domain event {EventType} for aggregate {AggregateId}",
                    domainEvent.EventType, domainEvent.AggregateId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error dispatching domain event {EventType} for aggregate {AggregateId}",
                    domainEvent.EventType, domainEvent.AggregateId);
                throw;
            }
        }

        _logger.LogInformation("Successfully dispatched {EventCount} domain events", domainEvents.Count);
    }

    /// <summary>
    /// Disposes the active transaction.
    /// </summary>
    private async Task DisposeTransactionAsync()
    {
        if (_transaction is { })
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (!_disposed)
        {
            _transaction?.Dispose();
            _context?.Dispose();
            _disposed = true;
        }
    }
}
