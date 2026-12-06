using FinTrack.Web.Data;
using FinTrack.Web.Models.Entities;
using FinTrack.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinTrack.Web.Controllers;

[Authorize(Roles = "2")]
public class AdminController : Controller
{
    private readonly AppDbContext _context;

    public AdminController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index(string searchString)
    {
        var query = _context.Users.AsNoTracking().AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            query = query.Where(u => EF.Functions.ILike(u.Email, $"%{searchString}%") ||
                                     EF.Functions.ILike(u.FullName, $"%{searchString}%"));
        }

        var users = await query.OrderBy(u => u.RoleLevel).ThenBy(u => u.FullName).ToListAsync();

        return View(new AdminUserIndexViewModel { Users = users, SearchString = searchString });
    }

    public IActionResult Create() => View(new UserFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        if (string.IsNullOrEmpty(model.Password) || model.Password.Length < 8)
        {
            ModelState.AddModelError("Password", "Password must be at least 8 characters.");
            return View(model);
        }

        if (await _context.Users.AnyAsync(u => u.Email == model.Email))
        {
            ModelState.AddModelError("Email", "Email is already taken.");
            return View(model);
        }

        var user = new User
        {
            FullName = model.FullName,
            Email = model.Email,
            RoleLevel = model.RoleLevel,
            IsActive = model.IsActive
        };

        var hasher = new PasswordHasher<User>();
        user.PasswordHash = hasher.HashPassword(user, model.Password);

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(long? id)
    {
        if (id == null) return NotFound();
        var user = await _context.Users.FindAsync(id);
        if (user == null) return NotFound();

        return View(new UserFormViewModel
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            RoleLevel = user.RoleLevel,
            IsActive = user.IsActive
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, UserFormViewModel model)
    {
        if (id != model.Id || !ModelState.IsValid) return View(model);

        var user = await _context.Users.FindAsync(id);
        if (user == null) return NotFound();

        var currentAdminId = long.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

        if (user.Id == currentAdminId && model.RoleLevel < 2)
        {
            ModelState.AddModelError("RoleLevel", "You cannot demote yourself. Another admin must do it.");
            return View(model);
        }

        if (user.Id == currentAdminId && !model.IsActive)
        {
            ModelState.AddModelError("IsActive", "You cannot deactivate your own account.");
            return View(model);
        }

        if (user.RoleLevel == 2 && model.RoleLevel < 2)
        {
            var adminCount = await _context.Users.CountAsync(u => u.RoleLevel == 2 && u.IsActive);
            if (adminCount <= 1)
            {
                ModelState.AddModelError("RoleLevel", "You cannot demote the last remaining active Administrator.");
                return View(model);
            }
        }

        // SAFEGUARD 4: Cannot deactivate the last remaining Admin
        if (user.RoleLevel == 2 && user.IsActive && !model.IsActive)
        {
            var activeAdminCount = await _context.Users.CountAsync(u => u.RoleLevel == 2 && u.IsActive);
            if (activeAdminCount <= 1)
            {
                ModelState.AddModelError("IsActive", "You cannot deactivate the last remaining active Administrator.");
                return View(model);
            }
        }

        user.FullName = model.FullName;
        user.Email = model.Email;
        user.RoleLevel = model.RoleLevel;
        user.IsActive = model.IsActive;

        if (!string.IsNullOrEmpty(model.Password))
        {
            if (model.Password.Length < 8)
            {
                ModelState.AddModelError("Password", "Password must be at least 8 characters.");
                return View(model);
            }
            var hasher = new PasswordHasher<User>();
            user.PasswordHash = hasher.HashPassword(user, model.Password);
        }

        _context.Update(user);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(long? id)
    {
        if (id == null) return NotFound();
        var user = await _context.Users.FirstOrDefaultAsync(m => m.Id == id);
        if (user == null) return NotFound();

        var currentAdminId = long.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

        if (user.Id == currentAdminId)
        {
            TempData["Error"] = "You cannot delete your own account.";
            return RedirectToAction(nameof(Index));
        }

        return View(user);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return NotFound();

        var currentAdminId = long.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

        if (user.Id == currentAdminId)
        {
            TempData["Error"] = "You cannot delete your own account.";
            return RedirectToAction(nameof(Index));
        }

        if (user.RoleLevel == 2)
        {
            var adminCount = await _context.Users.CountAsync(u => u.RoleLevel == 2 && u.IsActive);
            if (adminCount <= 1)
            {
                TempData["Error"] = "You cannot delete the last remaining Administrator.";
                return RedirectToAction(nameof(Index));
            }
        }

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}