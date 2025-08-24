using Microsoft.EntityFrameworkCore;
using NexusCore.Core.Repositories;
using NexusCore.Core.SharedKernel;
using NexusCore.Domain.Repositories.Base;
using NexusCore.Infrastructure.Data;
using System.Linq.Expressions;

namespace NexusCore.Infrastructure.Repositories.Base;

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

    public IQueryable<TEntity> GetAllQueryable() =>
        _dbSet.AsQueryable();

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
