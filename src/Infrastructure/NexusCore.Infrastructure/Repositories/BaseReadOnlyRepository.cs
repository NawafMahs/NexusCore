using Microsoft.EntityFrameworkCore;
using NexusCore.Core.Repositories;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Repositories;
using NexusCore.Infrastructure.Data;
using System.Linq.Expressions;

namespace NexusCore.Infrastructure.Repositories;

internal abstract class BaseReadOnlyRepository<TEntity, TKey> : IReadOnlyRepository<TEntity, TKey>, IDisposable
    where TEntity : class, IEntity<TKey>
    where TKey : IEquatable<TKey>
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
    private readonly ApplicationDbContext _context;
    protected readonly DbSet<TEntity> _dbSet;

    protected BaseReadOnlyRepository(IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        _context = _contextFactory.CreateDbContext();
        _dbSet = _context.Set<TEntity>();
    }

    #region Get Methods

    public async Task<List<TEntity>> GetAllAsync() =>
        await _dbSet.ToListAsync();

    public IQueryable<TProjection> GetAll<TProjection>(Expression<Func<TEntity, TProjection>> selector) =>
        _dbSet.Select(selector).AsQueryable();

    public async Task<TEntity?> GetAsync(Expression<Func<TEntity, bool>> predicate) =>
        await _dbSet.FirstOrDefaultAsync(predicate);

    public async Task<TProjection?> GetAsync<TProjection>(
        Expression<Func<TEntity, bool>> predicate,
        Expression<Func<TEntity, TProjection>> selector) =>
        await _dbSet.Where(predicate).Select(selector).FirstOrDefaultAsync();

    public async Task<TEntity?> GetByIdAsync(TKey id) =>
        await _dbSet.FindAsync(id);

    #endregion

    #region Any / Count

    public async Task<bool> AnyAsync(TKey id) =>
        await _dbSet.AnyAsync(x => x.Id.Equals(id));

    public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate) =>
        await _dbSet.AnyAsync(predicate);

    public async Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default) =>
        await _dbSet.CountAsync(predicate, cancellationToken);

    #endregion

    #region Paging

    public virtual async Task<PagedResult<TEntity>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var totalCount = await _dbSet.CountAsync(cancellationToken);
        var items = await _dbSet
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return PagedResult<TEntity>.Create(items, pageNumber, pageSize, totalCount);
    }

    public virtual async Task<PagedResult<TEntity>> GetPagedAsync(
        Expression<Func<TEntity, bool>> predicate,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(predicate);
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return PagedResult<TEntity>.Create(items, pageNumber, pageSize, totalCount);
    }

    #endregion

    #region IDisposable

    private bool _disposed = false;

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                _context.Dispose(); // Dispose the DbContext
            }

            _disposed = true;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    #endregion
}
