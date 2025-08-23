using Microsoft.EntityFrameworkCore;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Repositories.Base;
using NexusCore.Infrastructure.Data;

namespace NexusCore.Infrastructure.Repositories.Base;

/// <summary>
/// Base class for write-only repositories, providing standard CRUD operations.
/// Implements <see cref="IWriteOnlyRepository{TEntity, TKey}"/> for a specific entity type.
/// </summary>
/// <typeparam name="TEntity">The type of entity the repository manages.</typeparam>
/// <typeparam name="TKey">The type of the entity's primary key.</typeparam>
internal abstract class BaseWriteOnlyRepository<TEntity, TKey> : IWriteOnlyRepository<TEntity, TKey>, IDisposable
    where TEntity : class, IEntity<TKey>
    where TKey : IEquatable<TKey>
{
    /// <summary>
    /// The Entity Framework <see cref="DbSet{TEntity}"/> for this entity.
    /// </summary>
    private readonly DbSet<TEntity> _dbSet;

    /// <summary>
    /// The application's DbContext.
    /// </summary>
    protected readonly ApplicationDbContext Context;

    /// <summary>
    /// Initializes a new instance of the <see cref="BaseWriteOnlyRepository{TEntity, TKey}"/> class.
    /// </summary>
    /// <param name="context">The application's DbContext instance.</param>
    protected BaseWriteOnlyRepository(ApplicationDbContext context)
    {
        Context = context ?? throw new ArgumentNullException(nameof(context));
        _dbSet = context.Set<TEntity>();
    }

    /// <summary>
    /// Adds a new entity to the repository.
    /// </summary>
    /// <param name="entity">The entity to add.</param>
    public void Add(TEntity entity)
    {
        if (entity is null) throw new ArgumentNullException(nameof(entity));
        _dbSet.Add(entity);
    }

    /// <summary>
    /// Asynchronously adds a new entity to the repository.
    /// </summary>
    /// <param name="entity">The entity to add.</param>
    public async Task AddAsync(TEntity entity)
    {
        if (entity is null) throw new ArgumentNullException(nameof(entity));
        await _dbSet.AddAsync(entity);
    }

    /// <summary>
    /// Adds a range of entities to the repository.
    /// </summary>
    /// <param name="entities">The collection of entities to add.</param>
    public void AddRange(IEnumerable<TEntity> entities)
    {
        if (entities is null) throw new ArgumentNullException(nameof(entities));
        _dbSet.AddRange(entities);
    }

    /// <summary>
    /// Asynchronously adds a range of entities to the repository.
    /// </summary>
    /// <param name="entities">The collection of entities to add.</param>
    public Task AddRangeAsync(IEnumerable<TEntity> entities)
    {
        if (entities is null) throw new ArgumentNullException(nameof(entities));
        return _dbSet.AddRangeAsync(entities);
    }

    /// <summary>
    /// Updates an existing entity in the repository.
    /// </summary>
    /// <param name="entity">The entity to update.</param>
    public void Update(TEntity entity)
    {
        if (entity is null) throw new ArgumentNullException(nameof(entity));
        _dbSet.Update(entity);
    }

    /// <summary>
    /// Removes an entity from the repository.
    /// </summary>
    /// <param name="entity">The entity to remove.</param>
    public void Remove(TEntity entity)
    {
        if (entity is null) throw new ArgumentNullException(nameof(entity));
        _dbSet.Remove(entity);
    }

    /// <summary>
    /// Removes an entity from the repository by its ID.
    /// </summary>
    /// <param name="id">The ID of the entity to remove.</param>
    public void Remove(TKey id)
    {
        if (id is null) throw new ArgumentNullException(nameof(id));
        _dbSet.Where(x => x.Id.Equals(id)).ExecuteDelete();
    }

    /// <summary>
    /// Asynchronously removes an entity from the repository by its ID.
    /// </summary>
    /// <param name="id">The ID of the entity to remove.</param>
    public async Task RemoveByIdAsync(TKey id)
    {
        if (id is null) throw new ArgumentNullException(nameof(id));
        await _dbSet.Where(x => x.Id.Equals(id)).ExecuteDeleteAsync();
    }

    /// <summary>
    /// Removes a range of entities from the repository.
    /// </summary>
    /// <param name="entities">The entities to remove.</param>
    public void RemoveRange(IEnumerable<TEntity> entities)
    {
        if (entities is null) throw new ArgumentNullException(nameof(entities));
        _dbSet.RemoveRange(entities);
    }

    /// <summary>
    /// Disposes the repository and releases the underlying DbContext.
    /// </summary>
    public void Dispose()
    {
        Context?.Dispose();
        GC.SuppressFinalize(this);
    }
}

