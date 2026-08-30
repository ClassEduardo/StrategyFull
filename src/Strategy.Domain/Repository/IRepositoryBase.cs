using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Strategy.Domain.Repository
{
    public interface IRepositoryBase<T> where T : class
    {
        IQueryable<T> Query();
        Task<T?> FindThenIncludeAsync(CancellationToken ct, Expression<Func<T, bool>> predicate, params Func<IQueryable<T>, IQueryable<T>>[] includeActions);
        Task<T> AddAsync(T entity, CancellationToken ct);
        Task UpdateAsync(T entity, CancellationToken ct);
        Task DeleteAsync(T entity, CancellationToken ct);
        Task SaveChangesAsync(CancellationToken ct);
    }
}