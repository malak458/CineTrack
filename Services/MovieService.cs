using Microsoft.EntityFrameworkCore;
using MonProjetMvc.Data;
using MonProjetMvc.Models;
using MonProjetMvc.Models.ViewModel;
using MonProjetMvc.Repositories;

namespace MonProjetMvc.Services;

public class MovieService : IMovieService
{
    private readonly IMovieRepository _movies;
    private readonly IGenericRepository<Genre> _genres;
    private readonly IUnitOfWork<ApplicationDbContext> _uow;

    public MovieService(IMovieRepository movies, IGenericRepository<Genre> genres,
                        IUnitOfWork<ApplicationDbContext> uow)
    {
        _movies = movies; _genres = genres; _uow = uow;
    }

   
    public async Task<PagedResult<Movie>> GetPagedAsync(string? sortOrder, int page, int pageSize)
    {
        var query = _movies.Query().Include(m => m.Genre).AsQueryable();
        query = sortOrder switch
        {
            "name_desc"  => query.OrderByDescending(m => m.Name),
            "genre_asc"  => query.OrderBy(m => m.Genre!.Name),
            "genre_desc" => query.OrderByDescending(m => m.Genre!.Name),
            _            => query.OrderBy(m => m.Name)
        };
        pageSize = Math.Clamp(pageSize, 1, 50);
        var total = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        page = Math.Clamp(page, 1, totalPages);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PagedResult<Movie>(items, page, pageSize, totalPages);
    }

    public Task<Movie?> GetByIdAsync(int id)
        => _movies.Query().Include(m => m.Genre).FirstOrDefaultAsync(m => m.Id == id);

    public async Task CreateAsync(Movie movie)
    {
        movie.IsAvailable = true;
        await _movies.AddAsync(movie);
        await _uow.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(Movie input)
    {
        var movie = await _movies.GetByIdAsync(input.Id);      // avec suivi
        if (movie is null) return false;
        movie.Name = input.Name;
        movie.GenreId = input.GenreId;
        await _uow.SaveChangesAsync();
        return true;
    }

    public async Task DeleteAsync(int id)
    {
        var movie = await _movies.GetByIdAsync(id);
        if (movie is null) return;
        _movies.Remove(movie);
        await _uow.SaveChangesAsync();
    }

  
    public Task<List<Movie>> GetByGenreNameAsync(string genreName)
        => _movies.Query().Include(m => m.Genre)
                  .Where(m => m.Genre!.Name == genreName)
                  .ToListAsync();

   
    public Task<List<Movie>> GetOrderedByNameThenGenreAsync()
        => _movies.Query().Include(m => m.Genre)
                  .OrderBy(m => m.Name).ThenBy(m => m.Genre!.Name)
                  .ToListAsync();

    
    public Task<List<Movie>> GetByGenreIdAsync(Guid genreId) => _movies.GetByGenreAsync(genreId);

  
  public async Task<PagedResult<Movie>> GetAvailableByGenrePagedAsync(
      Guid genreId, string? sortOrder, int page, int pageSize)
  {
    var query = _movies.Query().Include(m => m.Genre)
                       .Where(m => m.IsAvailable && m.GenreId == genreId);

    query = sortOrder == "name_desc" ? query.OrderByDescending(m => m.Name)
: query.OrderBy(m => m.Name);

    pageSize = Math.Clamp(pageSize, 1, 50);
    var total = await query.CountAsync();
    var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
    page = Math.Clamp(page, 1, totalPages);

    var paged = query.Skip((page - 1) * pageSize).Take(pageSize);
    Console.WriteLine("=== SQL (requête 4) ===\n" + paged.ToQueryString());

    return new PagedResult<Movie>(await paged.ToListAsync(), page, pageSize, totalPages);
  }
       
public async Task<List<Movie>> GetAvailableByGenreBadAsync(Guid genreId, int page, int pageSize)
{
    var allQuery = _movies.Query().Include(m => m.Genre);
    Console.WriteLine("=== SQL requête 4 (FAUTIVE) ===\n" + allQuery.ToQueryString());

    var all = await allQuery.ToListAsync();     

    return all.Where(m => m.IsAvailable && m.GenreId == genreId)    
              .OrderBy(m => m.Name)
              .Skip((page - 1) * pageSize).Take(pageSize)
              .ToList();
}

   
    public Task<List<MovieListItemVm>> GetMovieListAsync()
        => _movies.Query().OrderBy(m => m.Name)
                  .Select(m => new MovieListItemVm(m.Name, m.Genre!.Name, m.IsAvailable))
                  .ToListAsync();

  
  public async Task<List<GenreCountVm>> GetMovieCountByGenreAsync()
  {
    var counts = await _movies.Query()
        .GroupBy(m => m.GenreId)
        .Select(g => new { GenreId = g.Key, Count = g.Count() })
        .ToListAsync();                                         

    var genres = await _genres.GetAllAsync();                   
    return genres
        .Select(g => new GenreCountVm(g.Name, counts.FirstOrDefault(c => c.GenreId == g.Id)?.Count ?? 0))
        .OrderByDescending(x => x.MovieCount).ThenBy(x => x.GenreName)
        .ToList();
  }


    public async Task<List<Movie>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable)
    {
        var q = _movies.Query().Include(m => m.Genre).AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var k = keyword.Trim().ToLower();
            q = q.Where(m => m.Name.ToLower().Contains(k));
        }
        if (genreId.HasValue) q = q.Where(m => m.GenreId == genreId.Value);
        if (onlyAvailable) q = q.Where(m => m.IsAvailable);

        return await q.OrderBy(m => m.Name).ToListAsync();
    }


    
}