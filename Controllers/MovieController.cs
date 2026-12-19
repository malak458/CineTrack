using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MonProjetMvc.Models;
using MonProjetMvc.Models.ViewModel;
using MonProjetMvc.Repositories;
using MonProjetMvc.Services;
using Microsoft.AspNetCore.Authorization;

namespace MonProjetMvc.Controllers;

public class MovieController : Controller
{
    private readonly IMovieService _movies;
    private readonly IGenreService _genres;
    private readonly IReviewRepository _reviews;
    private readonly ICustomerService _customers;

    public MovieController(IMovieService movies, IGenreService genres, IReviewRepository reviews,
                           ICustomerService customers)
    {
        _movies = movies; _genres = genres; _reviews = reviews; _customers = customers;
    }

    private async Task LoadGenresAsync(Guid? selected = null)
        => ViewBag.Genres = new SelectList(await _genres.GetAllAsync(), "Id", "Name", selected);
[AllowAnonymous]
    public async Task<IActionResult> Index(string? sortOrder, int page = 1, int pageSize = 5)
    {
        ViewData["CurrentSort"] = sortOrder;
        ViewData["NameSort"] = (sortOrder is null or "name_asc") ? "name_desc" : "name_asc";
        ViewData["GenreSort"] = sortOrder == "genre_asc" ? "genre_desc" : "genre_asc";

        var result = await _movies.GetPagedAsync(sortOrder, page, pageSize);
        ViewBag.Page = result.Page; ViewBag.PageSize = result.PageSize; ViewBag.TotalPages = result.TotalPages;
        return View(result.Items);
    }
[AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var movie = await _movies.GetByIdAsync(id);
        if (movie is null) return NotFound();

        var vm = new MovieDetailsViewModel
        {
            Movie = movie,
            Reviews = await _reviews.GetByMovieAsync(id),
            AverageRating = await _reviews.GetAverageAsync(id),
            Customers = (await _customers.GetListAsync())
                .Select(customer => new SelectListItem(customer.Name, customer.Id.ToString()))
                .ToList()
        };
        return View(vm);
    }

[Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        await LoadGenresAsync();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie movie)
    {
        if (!ModelState.IsValid) { await LoadGenresAsync(movie.GenreId); return View(movie); }
        await _movies.CreateAsync(movie);
        return RedirectToAction(nameof(Index));
    }
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var movie = await _movies.GetByIdAsync(id);
        if (movie is null) return NotFound();
        await LoadGenresAsync(movie.GenreId);
        return View(movie);
    }
    [Authorize(Roles = "Admin")]

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,GenreId")] Movie input)
    {
        if (id != input.Id) return BadRequest();
        if (!ModelState.IsValid) { await LoadGenresAsync(input.GenreId); return View(input); }
        return await _movies.UpdateAsync(input) ? RedirectToAction(nameof(Index)) : NotFound();
    }

[Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var movie = await _movies.GetByIdAsync(id);
        return movie is null ? NotFound() : View(movie);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _movies.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddReview(int movieId,
        [Bind("Author,Rating,Comment,Spoiler,Language")] Review review, string? tags)
    {
        if (string.IsNullOrWhiteSpace(review.Author) || review.Rating is < 1 or > 5)
        {
            TempData["Error"] = "Auteur obligatoire et note comprise entre 1 et 5.";
            return RedirectToAction(nameof(Details), new { id = movieId });
        }
        review.MovieId = movieId;
        review.Tags = (tags ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
        await _reviews.AddAsync(review);
        return RedirectToAction(nameof(Details), new { id = movieId });
    }
}