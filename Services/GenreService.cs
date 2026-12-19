using Microsoft.EntityFrameworkCore;
using MonProjetMvc.Data;
using MonProjetMvc.Models;
using MonProjetMvc.Repositories;

namespace MonProjetMvc.Services;

public interface IGenreService
{
    Task<List<Genre>> GetAllAsync();
    Task CreateAsync(Genre genre);
    Task<bool> CanDeleteGenreAsync(Guid id);
    Task<bool> DeleteAsync(Guid id);
}

public class GenreService : IGenreService
{
    private readonly IGenericRepository<Genre> _genres;
    private readonly IGenericRepository<Movie> _movies;
    private readonly IUnitOfWork<ApplicationDbContext> _uow;

    public GenreService(IGenericRepository<Genre> genres, IGenericRepository<Movie> movies,
                        IUnitOfWork<ApplicationDbContext> uow)
    {
        _genres = genres;
        _movies = movies;
        _uow = uow;
    }

    public Task<List<Genre>> GetAllAsync() => _genres.Query().OrderBy(g => g.Name).ToListAsync();

    public async Task CreateAsync(Genre genre)
    {
        await _genres.AddAsync(genre);       
        await _uow.SaveChangesAsync();      
    }

    public async Task<bool> CanDeleteGenreAsync(Guid id)
        => !await _movies.Query().AnyAsync(movie => movie.GenreId == id);

    public async Task<bool> DeleteAsync(Guid id)
    {
        if (!await CanDeleteGenreAsync(id)) return false;

        var genre = await _genres.GetByIdAsync(id);
        if (genre is null) return false;

        _genres.Remove(genre);
        await _uow.SaveChangesAsync();
        return true;
    }
}