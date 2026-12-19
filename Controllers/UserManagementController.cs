using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MonProjetMvc.Models;
using MonProjetMvc.Models.ViewModel;

namespace MonProjetMvc.Controllers;

[Authorize(Roles = "Admin")]
public class UserManagementController : Controller
{
    private readonly UserManager<ApplicationUser> _users;
    public UserManagementController(UserManager<ApplicationUser> users) => _users = users;

    public async Task<IActionResult> Index()
    {
        var list = await _users.Users.AsNoTracking()
            .OrderBy(u => u.Email)
            .Select(u => new UserListItemVm(u.Email ?? "", u.City ?? ""))
            .ToListAsync();
        return View(list);
    }
}