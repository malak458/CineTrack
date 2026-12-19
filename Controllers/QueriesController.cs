using Microsoft.AspNetCore.Mvc;
using MonProjetMvc.Models.ViewModel;
using MonProjetMvc.Services;
using Microsoft.AspNetCore.Authorization;

namespace MonProjetMvc.Controllers;
[Authorize(Roles = "Admin")]
public class QueriesController : Controller
{
    private readonly IMovieService _movies;
    private readonly IGenreService _genres;
    private readonly IRentalService _rentals;

    public QueriesController(IMovieService movies, IGenreService genres, IRentalService rentals)
    { _movies = movies; _genres = genres; _rentals = rentals; }

    
    public async Task<IActionResult> Index(string genre = "Action", string? keyword = null, int customerId = 1)
    {
        var genres = await _genres.GetAllAsync();
        var g = genres.FirstOrDefault(x => x.Name == genre) ?? genres.FirstOrDefault();
        if (g is null) return Content("Aucun genre en base : appliquez le seed.");

        
        var vm = new QueriesVm
        {
            GenreName = g.Name,
            CanDeleteGenre = await _genres.CanDeleteGenreAsync(g.Id),
            ByGenreName = await _movies.GetByGenreNameAsync(g.Name),
            OrderedByNameThenGenre = await _movies.GetOrderedByNameThenGenreAsync(),
            ByGenreId = await _movies.GetByGenreIdAsync(g.Id),
            AvailablePaged = await _movies.GetAvailableByGenrePagedAsync(g.Id, null, 1, 5),
            MovieList = await _movies.GetMovieListAsync(),
            CountByGenre = await _movies.GetMovieCountByGenreAsync(),
            SearchResult = await _movies.SearchAsync(keyword, g.Id, false),
            LastRentals = await _rentals.GetLastRentalsAsync(customerId, 3),
            MostRented = await _rentals.GetMostRentedMoviesAsync(3),
            NeverRented = await _rentals.GetNeverRentedMoviesAsync(),
            AverageRentals = await _rentals.GetAverageRentalsPerCustomerAsync()
        };
        return View(vm);
    }
}