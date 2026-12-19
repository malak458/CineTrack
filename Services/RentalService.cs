using Microsoft.EntityFrameworkCore;
using MonProjetMvc.Data;
using MonProjetMvc.Models;
using MonProjetMvc.Models.ViewModel;
using MonProjetMvc.Repositories;

namespace MonProjetMvc.Services;

public interface IRentalService
{
    Task<RentalResult> RentAsync(int movieId, int customerId);
    Task<List<RentalHistoryItemVm>> GetRentalHistoryAsync(int customerId);
    Task<RentalHistoryItemVm?> GetRentalDetailsAsync(int rentalId, int customerId);      // sécurisé (Q11)
    Task<RentalHistoryItemVm?> GetRentalDetailsInsecureAsync(int rentalId);              // vulnérable (Q11, démo)
    Task<List<RentalHistoryItemVm>> GetLastRentalsAsync(int customerId, int n);          // 9
    Task<List<MostRentedVm>> GetMostRentedMoviesAsync(int top);                          // 10
    Task<List<Movie>> GetNeverRentedMoviesAsync();                                       // 11
    Task<double> GetAverageRentalsPerCustomerAsync();                                    // 12
}

public class RentalService : IRentalService
{
    private readonly IGenericRepository<Rental> _rentals;
    private readonly IGenericRepository<Customer> _customers;
    private readonly IMovieRepository _movies;
    private readonly IUnitOfWork<ApplicationDbContext> _catalogUow;
    private readonly IUnitOfWork<RentalDbContext> _rentalUow;
    private readonly ILogger<RentalService> _logger;

    public RentalService(IGenericRepository<Rental> rentals, IGenericRepository<Customer> customers,
        IMovieRepository movies, IUnitOfWork<ApplicationDbContext> catalogUow,
        IUnitOfWork<RentalDbContext> rentalUow, ILogger<RentalService> logger)
    {
        _rentals = rentals; _customers = customers; _movies = movies;
        _catalogUow = catalogUow; _rentalUow = rentalUow; _logger = logger;
    }

    // ---------- Location (deux bases) ----------
    public async Task<RentalResult> RentAsync(int movieId, int customerId)
    {
        var movie = await _movies.GetByIdAsync(movieId);              
        if (movie is null) return new(false, "Film introuvable.");

        if (await _rentals.Query().AnyAsync(r => r.MovieId == movieId && r.CustomerId == customerId))
            return new(false, "Vous avez déjà loué ce film.");

        if (!movie.IsAvailable) return new(false, "Ce film n'est pas disponible.");

       
        movie.IsAvailable = false;
        try { await _catalogUow.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            return new(false, "Ce film vient d'être loué par un autre client.");
        }

      
        try
        {
            await _rentals.AddAsync(new Rental { MovieId = movieId, CustomerId = customerId, RentedAt = DateTime.UtcNow });
            await _rentalUow.SaveChangesAsync();
            return new(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Échec de la location, compensation en cours.");
            try { movie.IsAvailable = true; await _catalogUow.SaveChangesAsync(); }   
            catch (Exception ex2) { _logger.LogCritical(ex2, "Compensation échouée pour le film {MovieId}.", movieId); }
            return new(false, "La location a échoué, veuillez réessayer.");
        }
    }

    
    public async Task<List<RentalHistoryItemVm>> GetRentalHistoryAsync(int customerId)
    {
        var rentals = await _rentals.Query()                                  
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.RentedAt)
            .ToListAsync();
        return await ToHistoryAsync(rentals);                                  // 
    }

    private async Task<List<RentalHistoryItemVm>> ToHistoryAsync(List<Rental> rentals)
    {
        var ids = rentals.Select(r => r.MovieId).Distinct().ToList();
        var titles = await _movies.Query()
            .Where(m => ids.Contains(m.Id))                                    // 
            .ToDictionaryAsync(m => m.Id, m => m.Name);

        return rentals
            .Select(r => new RentalHistoryItemVm(r.Id, titles.GetValueOrDefault(r.MovieId, "(film supprimé)"), r.RentedAt))
            .ToList();
    }

    
    public async Task<RentalHistoryItemVm?> GetRentalDetailsInsecureAsync(int rentalId)
    {
        var r = await _rentals.Query().FirstOrDefaultAsync(x => x.Id == rentalId);   
        return r is null ? null : (await ToHistoryAsync(new List<Rental> { r })).First();
    }

    public async Task<RentalHistoryItemVm?> GetRentalDetailsAsync(int rentalId, int customerId)
    {
        var r = await _rentals.Query().FirstOrDefaultAsync(x => x.Id == rentalId && x.CustomerId == customerId);
        return r is null ? null : (await ToHistoryAsync(new List<Rental> { r })).First();
    }

    
    public async Task<List<RentalHistoryItemVm>> GetLastRentalsAsync(int customerId, int n)
    {
        var rentals = await _rentals.Query()
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.RentedAt)
            .Take(n)
            .ToListAsync();
        return await ToHistoryAsync(rentals);
    }

    
    public async Task<List<MostRentedVm>> GetMostRentedMoviesAsync(int top)
    {
        var grouped = await _rentals.Query()
            .GroupBy(r => r.MovieId)
            .Select(g => new { MovieId = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(top)
            .ToListAsync();

        var ids = grouped.Select(x => x.MovieId).ToList();
        var titles = await _movies.Query().Where(m => ids.Contains(m.Id)).ToDictionaryAsync(m => m.Id, m => m.Name);

        return grouped.Select(x => new MostRentedVm(titles.GetValueOrDefault(x.MovieId, "?"), x.Count)).ToList();
    }

    
    public async Task<List<Movie>> GetNeverRentedMoviesAsync()
    {
        var rentedIds = await _rentals.Query().Select(r => r.MovieId).Distinct().ToListAsync();  
        return await _movies.Query().Include(m => m.Genre)
                            .Where(m => !rentedIds.Contains(m.Id))                                
                            .ToListAsync();
    }

    
    public async Task<double> GetAverageRentalsPerCustomerAsync()
    {
        var avg = await _customers.Query().AverageAsync(c => (double?)c.Rentals.Count);   
        return avg ?? 0;
    }
}