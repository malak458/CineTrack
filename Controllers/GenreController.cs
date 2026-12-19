using Microsoft.AspNetCore.Mvc;
using MonProjetMvc.Models;
using MonProjetMvc.Services;
using Microsoft.AspNetCore.Authorization;

namespace MonProjetMvc.Controllers;

public class GenreController : Controller
{
    private readonly IGenreService _genres;
    public GenreController(IGenreService genres) => _genres = genres;

    public async Task<IActionResult> Index() => View(await _genres.GetAllAsync());

    [Authorize(Roles = "Admin")]
    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]

    public async Task<IActionResult> Create([Bind("Name")] Genre genre)
    {
        if (!ModelState.IsValid) return View(genre);
        await _genres.CreateAsync(genre);
        return RedirectToAction(nameof(Index));
    }
[Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        if (!await _genres.DeleteAsync(id))
            TempData["Error"] = "Impossible de supprimer : ce genre contient des films.";
        return RedirectToAction(nameof(Index));
    }
}