using Microsoft.EntityFrameworkCore;
using MonProjetMvc.Data;
using MonProjetMvc.Models;

namespace MonProjetMvc.Services;

public class RentalService
{
    private readonly ApplicationDbContext _catalog;
    private readonly RentalDbContext _rental;

    public RentalService(ApplicationDbContext catalog, RentalDbContext rental)
    {
        _catalog = catalog;
        _rental = rental;
    }

    
    public async Task<string?> RentAsync(int movieId, int customerId)
    {
        
        var client = await _rental.Customers.FindAsync(customerId);
        if (client == null) return "Client introuvable.";

        var movie = await _catalog.Movies.FindAsync(movieId);
        if (movie == null) return "Film introuvable.";
        if (!movie.IsAvailable) return "Ce film n'est pas disponible.";

        // 2. Réserver le film (base catalogue)
        movie.IsAvailable = false;
        try
        {
            await _catalog.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return "Ce film vient d'être loué par quelqu'un d'autre.";
        }

        // 3. Créer la location (base location)
        try
        {
            _rental.Rentals.Add(new Rental
            {
                MovieId = movieId,
                CustomerId = customerId,
                RentedAt = DateTime.UtcNow
            });
            await _rental.SaveChangesAsync();
        }
        catch
        {
            // 4. Compensation : on annule l'étape 2
            movie.IsAvailable = true;
            await _catalog.SaveChangesAsync();
            return "La location a échoué, réessayez.";
        }

        return null; // succès
    }
}