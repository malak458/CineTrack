using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MonProjetMvc.Models;
using MonProjetMvc.Services;
using Microsoft.AspNetCore.Authorization;

namespace MonProjetMvc.Controllers;

[Authorize(Roles = "Admin")]
public class CustomerController : Controller
{
    private readonly ICustomerService _customers;
    public CustomerController(ICustomerService customers) => _customers = customers;

    public async Task<IActionResult> Index() => View(await _customers.GetListAsync());

    public async Task<IActionResult> Create() { await LoadMembershipsAsync(); return View(); }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Customer c)
    {
        if (!ModelState.IsValid)
        {
            await LoadMembershipsAsync();
            ViewBag.Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            return View(c);
        }
        await _customers.CreateAsync(c);
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadMembershipsAsync()
        => ViewBag.Memberships = (await _customers.GetMembershipTypesAsync())
            .Select(m => new SelectListItem { Text = m.Name, Value = m.Id.ToString() }).ToList();
}