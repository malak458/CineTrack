using Microsoft.EntityFrameworkCore;
using MonProjetMvc.Data;
using MonProjetMvc.Models;
using MonProjetMvc.Repositories;

namespace MonProjetMvc.Services;

public interface IGenreService
{
    Task<List<Genre>> GetAllAsync();
    Task CreateAsync(Genre genre);
}

public class GenreService : IGenreService
{
    private readonly IGenericRepository<Genre> _genres;
    private readonly IUnitOfWork<ApplicationDbContext> _uow;

    public GenreService(IGenericRepository<Genre> genres, IUnitOfWork<ApplicationDbContext> uow)
    {
        _genres = genres;
        _uow = uow;
    }

    public Task<List<Genre>> GetAllAsync() => _genres.Query().OrderBy(g => g.Name).ToListAsync();

    public async Task CreateAsync(Genre genre)
    {
        await _genres.AddAsync(genre);       // le repository prépare l'ajout
        await _uow.SaveChangesAsync();       // le service enregistre en base
    }
}