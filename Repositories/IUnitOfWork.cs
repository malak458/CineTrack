using Microsoft.EntityFrameworkCore;

namespace MonProjetMvc.Repositories;

public interface IUnitOfWork<TContext> where TContext : DbContext
{
    Task<int> SaveChangesAsync();
}

public class UnitOfWork<TContext> : IUnitOfWork<TContext> where TContext : DbContext
{
    private readonly TContext _context;
    public UnitOfWork(TContext context) => _context = context;
    public Task<int> SaveChangesAsync() => _context.SaveChangesAsync();
}