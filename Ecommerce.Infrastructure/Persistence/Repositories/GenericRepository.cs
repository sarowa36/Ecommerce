using Ecommerce.Application.Abstractions.Persistence;
using Ecommerce.Domain.Common;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Ecommerce.Infrastructure.Persistence.Repositories;

public class GenericRepository<T> : IRepository<T> where T : class
{
    protected readonly AppDbContext Context;
    protected DbSet<T> Table => Context.Set<T>();

    public GenericRepository(AppDbContext context)
    {
        Context = context;
    }

    public virtual async Task<T?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
    {
        var entity = await Table.FindAsync(new[] { id }, cancellationToken);
        if (entity is ISoftDeletable { IsDeleted: true })
            return null;

        return entity;
    }

    public virtual Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return Table.FirstOrDefaultAsync(predicate, cancellationToken);
    }

    public virtual Task<List<T>> GetListAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        IQueryable<T> query = Table;
        if (predicate != null)
            query = query.Where(predicate);

        return query.ToListAsync(cancellationToken);
    }

    public virtual Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return Table.AnyAsync(predicate, cancellationToken);
    }

    public virtual Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        return predicate != null
            ? Table.CountAsync(predicate, cancellationToken)
            : Table.CountAsync(cancellationToken);
    }

    public virtual async Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        await Table.AddAsync(entity, cancellationToken);
    }

    public virtual async Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
    {
        await Table.AddRangeAsync(entities, cancellationToken);
    }

    public virtual void Update(T entity)
    {
        Table.Update(entity);
    }

    public virtual void UpdateRange(IEnumerable<T> entities)
    {
        Table.UpdateRange(entities);
    }

    public virtual void Remove(T entity)
    {
        Table.Remove(entity);
    }

    public virtual void RemoveRange(IEnumerable<T> entities)
    {
        Table.RemoveRange(entities);
    }

    public virtual async Task<bool> RemoveByIdAsync(object id, CancellationToken cancellationToken = default)
    {
        var entity = await GetByIdAsync(id, cancellationToken);
        if (entity == null)
            return false;

        Table.Remove(entity);
        return true;
    }
}
