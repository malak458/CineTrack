using Microsoft.EntityFrameworkCore;
using MonProjetMvc.Data;
using MonProjetMvc.Models;

namespace MonProjetMvc.Repositories;

public interface IMovieRepository : IGenericRepository<Movie>
{
    Task<List<Movie>> GetByGenreAsync(Guid genreId);
    Task<List<Movie>> GetAvailableAsync();
}

public class MovieRepository : GenericRepository<Movie, ApplicationDbContext>, IMovieRepository
{
    public MovieRepository(ApplicationDbContext context) : base(context) { }

  
    public Task<List<Movie>> GetByGenreAsync(Guid genreId)
        => Set.AsNoTracking()
              .Include(m => m.Genre)
              .Where(m => m.GenreId == genreId)
              .ToListAsync();


    public Task<List<Movie>> GetAvailableAsync()
        => Set.AsNoTracking()
              .Include(m => m.Genre)
              .Where(m => m.IsAvailable)
              .ToListAsync();
}