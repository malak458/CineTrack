using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MonProjetMvc.Data;
using MonProjetMvc.Models;
using MonProjetMvc.Models.ViewModel;

namespace MonProjetMvc.Controllers;

public class CustomerController : Controller
{
    private readonly RentalDbContext _db;
    public CustomerController(RentalDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        // Méthode 1 : Include (entités complètes)
        var q1 = _db.Customers.AsNoTracking()
                     .Include(c => c.MembershipType)
                     .OrderBy(c => c.Name);

        // Méthode 2 : Select vers un ViewModel (colonnes utiles seulement)
        var q2 = _db.Customers.AsNoTracking()
                     .OrderBy(c => c.Name)
                     .Select(c => new CustomerListItemViewModel
                     {
                         Id = c.Id,
                         Name = c.Name,
                         Email = c.Email,
                         MembershipName = c.MembershipType!.Name,
                         DiscountPercent = c.MembershipType!.DiscountPercent
                     });

        Console.WriteLine("=== SQL Include ===\n" + q1.ToQueryString());
        Console.WriteLine("=== SQL Select ===\n"  + q2.ToQueryString());

        return View(await q2.ToListAsync());
    }

    public IActionResult Create()
    {
        LoadMemberships();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(Customer c)
    {
        if (!ModelState.IsValid)
        {
            LoadMemberships();
            ViewBag.Errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            return View(c);
        }
        _db.Customers.Add(c);
        _db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    private void LoadMemberships()
    {
        ViewBag.Memberships = _db.MembershipTypes.AsNoTracking()
            .Select(m => new SelectListItem { Text = m.Name, Value = m.Id.ToString() })
            .ToList();
    }
}