using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MonProjetMvc.Data;
using MonProjetMvc.Models;
using MonProjetMvc.Models.ViewModel;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace MonProjetMvc.Controllers
{
    public class MovieController : Controller
    {
        private readonly ApplicationDbContext _db;

        // Injection de dépendance du DbContext
        public MovieController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: /Movie
        

        public async Task<IActionResult> Index()
{
    var movies = await _db.Movies
        .Include(m => m.Genre)
        .ToListAsync();

    return View(movies);
}

        // GET: /Movie/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var movie = await _db.Movies
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.GenreId = new SelectList(
                await _db.Genres.ToListAsync(),
                "Id",
                "Name"
            );

            return View();
        }


[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(Movie movie)
{
    if (!ModelState.IsValid)
    {
        ViewBag.GenreId = new SelectList(
            await _db.Genres.ToListAsync(),
            "Id",
            "Name",
            movie.GenreId
        );

        return View(movie);
    }

    _db.Movies.Add(movie);

    await _db.SaveChangesAsync();

    return RedirectToAction(nameof(Index));
}

        public IActionResult Customer()
        {
            var movie = new Movie
            {
                Id = 1,
                Name = "Movie 1"
            };

            var customers = GetAllCustomers();

            var vm = new MovieCustomerViewModel
            {
                Movie = movie,
                Customers = customers
            };

            return View(vm);
        }


        public IActionResult CustomerDetails(int id)
        {
            var customer = GetAllCustomers()
                .FirstOrDefault(c => c.Id == id);

            if (customer == null)
            {
                return Content("Client introuvable");
            }

            return Content(customer.Name);
        }

        public IActionResult Edit(int id)
        {
            return Content("Test Id " + id);
        }

        // Attribut de routage obligatoire
        [Route("Movie/released/{year}/{month}")]
        public IActionResult ByRelease2(int month, int year)
        {
            return Content("Year: " + year + " Month: " + month);
        }

        // Routage par convention
        public IActionResult ByRelease1(int month, int year)
        {
            return Content("Year: " + year + " Month: " + month);
        }

        
        private List<Customer> GetAllCustomers()
        {
            return new List<Customer>
            {
                new Customer { Id = 1, Name = "Client 1" },
                new Customer { Id = 2, Name = "Client 2" }
            };
        }
    }
    
}
