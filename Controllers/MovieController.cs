using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MonProjetMvc.Data;
using MonProjetMvc.Models;
using MonProjetMvc.Models.ViewModel;
using MonProjetMvc.Services;

namespace MonProjetMvc.Controllers
{
    public class MovieController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly RentalDbContext _rentalDb;
        private readonly ReviewService _reviews;
        private readonly RentalService _rentalService;

        public MovieController(ApplicationDbContext db, RentalDbContext rentalDb,
                               ReviewService reviews, RentalService rentalService)
        {
            _db = db; _rentalDb = rentalDb; _reviews = reviews; _rentalService = rentalService;
        }

        private async Task LoadGenresAsync(Guid? selected = null)
        {
            ViewBag.Genres = new SelectList(
                await _db.Genres.AsNoTracking().OrderBy(g => g.Name).ToListAsync(),
                "Id", "Name", selected);
        }

        // INDEX : tri + pagination
        public async Task<IActionResult> Index(string? sortOrder, int page = 1, int pageSize = 5)
        {
            ViewData["CurrentSort"] = sortOrder;
            ViewData["NameSort"]  = (sortOrder is null or "name_asc") ? "name_desc" : "name_asc";
            ViewData["GenreSort"] = sortOrder == "genre_asc" ? "genre_desc" : "genre_asc";

            var query = _db.Movies.AsNoTracking().Include(m => m.Genre).AsQueryable();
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
            ViewBag.Page = page; ViewBag.PageSize = pageSize; ViewBag.TotalPages = totalPages;
            return View(items);
        }

        // DETAILS : film (SQL Server) + avis et moyenne (MongoDB) + clients (base location)
        public async Task<IActionResult> Details(int id)
        {
            var movie = await _db.Movies.AsNoTracking().Include(m => m.Genre)
                                 .FirstOrDefaultAsync(m => m.Id == id);
            if (movie is null) return NotFound();

            var vm = new MovieDetailsViewModel
            {
                Movie = movie,
                Reviews = await _reviews.GetByMovieAsync(id),
                AverageRating = await _reviews.GetAverageAsync(id),
                Customers = await _rentalDb.Customers.AsNoTracking()
                    .OrderBy(c => c.Name)
                    .Select(c => new SelectListItem { Text = c.Name, Value = c.Id.ToString() })
                    .ToListAsync()
            };
            return View(vm);
        }

        // CREATE
        public async Task<IActionResult> Create()
        {
            await LoadGenresAsync();
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie movie)
        {
            if (!ModelState.IsValid)
            {
                await LoadGenresAsync(movie.GenreId);
                return View(movie);
            }
            movie.IsAvailable = true;
            _db.Movies.Add(movie);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // EDIT
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _db.Movies.FindAsync(id);
            if (movie is null) return NotFound();
            await LoadGenresAsync(movie.GenreId);
            return View(movie);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,GenreId")] Movie input)
        {
            if (id != input.Id) return BadRequest();
            if (!ModelState.IsValid)
            {
                await LoadGenresAsync(input.GenreId);
                return View(input);
            }
            var movie = await _db.Movies.FindAsync(id);
            if (movie is null) return NotFound();
            movie.Name = input.Name;
            movie.GenreId = input.GenreId;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // DELETE
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _db.Movies.AsNoTracking().Include(m => m.Genre)
                                 .FirstOrDefaultAsync(m => m.Id == id);
            return movie is null ? NotFound() : View(movie);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _db.Movies.FindAsync(id);
            if (movie is not null)
            {
                _db.Movies.Remove(movie);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // LOCATION (deux bases)
        [HttpPost, ValidateAntiForgeryToken]
        [HttpPost]

public async Task<IActionResult> Rent(int movieId, int customerId)
{
    var erreur = await _rentalService.RentAsync(movieId, customerId);

    if (erreur == null)
        TempData["Success"] = "Film loué avec succès.";
    else
        TempData["Error"] = erreur;

    return RedirectToAction(nameof(Details), new { id = movieId });
}
        //mongodb
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(int movieId,
            [Bind("Author,Rating,Comment,Spoiler,Language")] Review review, string? tags)
        {
            if (string.IsNullOrWhiteSpace(review.Author) || review.Rating is < 1 or > 5)
            {
                TempData["Error"] = "Auteur obligatoire et note comprise entre 1 et 5.";
                return RedirectToAction(nameof(Details), new { id = movieId });
            }
            review.MovieId = movieId;
            review.Tags = (tags ?? "")
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();
            await _reviews.AddAsync(review);
            return RedirectToAction(nameof(Details), new { id = movieId });
        }

        
        public IActionResult Customer()
        {
            var vm = new MovieCustomerViewModel
            {
                Movie = new Movie { Id = 1, Name = "Movie 1" },
                Customers = GetAllCustomers()
            };
            return View(vm);
        }

        public IActionResult CustomerDetails(int id)
        {
            var customer = GetAllCustomers().FirstOrDefault(c => c.Id == id);
            return Content(customer is null ? "Client introuvable" : customer.Name);
        }

        [Route("Movie/released/{year:int:length(4)}/{month:int:range(1,12)?}")]
        public IActionResult ByRelease(int year, int? month)
            => Content(month.HasValue ? $"Year: {year} Month: {month}" : $"Year: {year}");

        private List<Customer> GetAllCustomers() => new()
        {
            new Customer { Id = 1, Name = "Client 1" },
            new Customer { Id = 2, Name = "Client 2" }
        };
    }
}