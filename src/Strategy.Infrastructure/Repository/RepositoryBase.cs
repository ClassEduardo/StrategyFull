using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Strategy.Domain.Repository;
using Strategy.Infrastructure.Data;

namespace Strategy.Infrastructure.Repository;

public class RepositoryBase<T>(
    AppDbContext context
) : IRepositoryBase<T> where T : class
{
    protected readonly AppDbContext _context = context;
    protected readonly DbSet<T> _dbSet = context.Set<T>();

    public virtual IQueryable<T> Query()
    {
        return _dbSet.AsQueryable();
    }

    public virtual async Task<T?> FindThenIncludeAsync(
        CancellationToken ct,
        Expression<Func<T, bool>> predicate,
        params Func<IQueryable<T>, IQueryable<T>>[] includeActions)
    {
        IQueryable<T> query = _dbSet;

        foreach (var includeAction in includeActions)
        {
            query = includeAction(query);
        }

        return await query
            .Where(predicate)
            .FirstOrDefaultAsync(ct);
    }

    public virtual async Task<T> AddAsync(T entity, CancellationToken ct)
    {
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync(ct);
        return entity;
    }

    public virtual async Task UpdateAsync(T entity, CancellationToken ct)
    {
        _dbSet.Update(entity);
        await _context.SaveChangesAsync(ct);
    }

    public virtual async Task DeleteAsync(T entity, CancellationToken ct)
    {
        _dbSet.Remove(entity);
        await _context.SaveChangesAsync(ct);
    }

    public virtual async Task SaveChangesAsync(CancellationToken ct)
    {
        await _context.SaveChangesAsync(ct);
    }
}