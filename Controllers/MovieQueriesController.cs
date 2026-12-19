using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MonProjetMvc.Models.ViewModel;
using MonProjetMvc.Services;
using Microsoft.AspNetCore.Authorization;

namespace MonProjetMvc.Controllers;

public class MovieQueriesController : Controller
{
  private readonly IMovieService _movies;
  private readonly IGenreService _genres;

  private readonly IRentalService _rentals;

  public MovieQueriesController(IMovieService movies, IGenreService genres, IRentalService rentals)
  {
    _movies = movies; _genres = genres; _rentals = rentals;
  }

[Authorize]
public IActionResult Secret() => Content("Page protégée, connecté en tant que : " + User.Identity?.Name);
  public async Task<IActionResult> Index(Guid? genreId, string? sortOrder, int page = 1, int pageSize = 3)
  {
    var genres = await _genres.GetAllAsync();
    var selected = genres.FirstOrDefault(g => g.Id == genreId) ?? genres.FirstOrDefault();
    if (selected is null) return Content("Aucun genre en base.");

    ViewBag.Genres = new SelectList(genres, "Id", "Name", selected.Id);
    ViewBag.GenreName = selected.Name;
    ViewBag.GenreId = selected.Id;
    ViewBag.SortOrder = sortOrder;

    ViewBag.ByName = await _movies.GetByGenreNameAsync(selected.Name);              
    ViewBag.Ordered = await _movies.GetOrderedByNameThenGenreAsync();               
    ViewBag.ById = await _movies.GetByGenreIdAsync(selected.Id);                   
    var paged = await _movies.GetAvailableByGenrePagedAsync(selected.Id, sortOrder, page, pageSize);   
    return View(paged);
  }

  
  public async Task<IActionResult> Bad(Guid genreId, int page = 1, int pageSize = 3)
  {
    var items = await _movies.GetAvailableByGenreBadAsync(genreId, page, pageSize);
    return Content("Version fautive : " + string.Join(", ", items.Select(m => m.Name))
                   + "\nRegardez le SQL dans le terminal.");
  }


public async Task<IActionResult> History(int customerId = 1)
{
    var history = await _rentals.GetRentalHistoryAsync(customerId);
    return Content(string.Join("\n", history.Select(h => $"{h.MovieTitle} - {h.RentedAt:dd/MM/yyyy HH:mm}")));
}
}