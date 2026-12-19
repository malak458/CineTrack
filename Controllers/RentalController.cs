using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MonProjetMvc.Models;
using MonProjetMvc.Models.ViewModel;
using MonProjetMvc.Services;

namespace MonProjetMvc.Controllers;

[Authorize]
public class RentalController : Controller
{
    private readonly IRentalService _rentals;
    private readonly ICustomerService _customers;
    private readonly UserManager<ApplicationUser> _userManager;

    public RentalController(IRentalService rentals, ICustomerService customers, UserManager<ApplicationUser> userManager)
    { _rentals = rentals; _customers = customers; _userManager = userManager; }

    private async Task<ApplicationUser?> CurrentUserAsync()
    {
        var userId = _userManager.GetUserId(User);                       // 1. utilisateur courant
        return userId is null ? null : await _userManager.FindByIdAsync(userId);
    }

    
    [HttpPost("Rental/Louer/{movieId:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Louer(int movieId)
    {
        var user = await CurrentUserAsync();
        if (user is null) return Challenge();

        var customerId = await _customers.EnsureCustomerForUserAsync(user);   
        var result = await _rentals.RentAsync(movieId, customerId);           

        if (!result.Success)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction("Details", "Movie", new { id = movieId });
        }
        TempData["Success"] = "Film loué avec succès.";
        return RedirectToAction(nameof(MesLocations));                        // 4.
    }

    
    public async Task<IActionResult> MesLocations()
    {
        var user = await CurrentUserAsync();
        if (user is null) return Challenge();

        var list = user.CustomerId is int id
            ? await _rentals.GetRentalHistoryAsync(id)
            : new List<RentalHistoryItemVm>();
        return View(list);
    }

    
    public async Task<IActionResult> Details(int id)
    {
        var user = await CurrentUserAsync();
        if (user?.CustomerId is not int customerId) return NotFound();

        var rental = await _rentals.GetRentalDetailsAsync(id, customerId);    
        return rental is null ? NotFound() : View(rental);
    }
}