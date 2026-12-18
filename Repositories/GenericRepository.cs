using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace MonProjetMvc.Repositories;

public class GenericRepository<T, TContext> : IGenericRepository<T>
    where T : class
    where TContext : DbContext
{
    protected readonly TContext Context;
    protected readonly DbSet<T> Set;

    public GenericRepository(TContext context)
    {
        Context = context;
        Set = context.Set<T>();
    }

    public IQueryable<T> Query() => Set.AsNoTracking();
    public async Task<List<T>> GetAllAsync() => await Set.AsNoTracking().ToListAsync();
    public async Task<T?> GetByIdAsync(object id) => await Set.FindAsync(id);
    public async Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate)
        => await Set.AsNoTracking().Where(predicate).ToListAsync();
    public async Task AddAsync(T entity) => await Set.AddAsync(entity);
    public void Update(T entity) => Set.Update(entity);
    public void Remove(T entity) => Set.Remove(entity);
}