using FinTrack.Web.Data;
using FinTrack.Web.Models.Entities;
using FinTrack.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinTrack.Web.Controllers;

public class LiabilitiesController : Controller
{
    private readonly AppDbContext _context;
    public LiabilitiesController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index(string sortOrder, string searchString, string liabilityTypeFilter, int pageNumber = 1, int pageSize = 10)
    {
        long userId = User.Identity!.IsAuthenticated ? long.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value) : 1;
        var isAdmin = User.IsInRole("2");
        var query = _context.Liabilities.AsNoTracking().AsQueryable();

        if (!isAdmin) query = query.Where(l => l.UserId == userId);

        if (!string.IsNullOrEmpty(searchString)) query = query.Where(l => EF.Functions.ILike(l.Title, $"%{searchString}%"));
        if (!string.IsNullOrEmpty(liabilityTypeFilter)) query = query.Where(l => l.LiabilityType == liabilityTypeFilter);

        ViewData["CurrentSort"] = sortOrder;
        ViewData["TitleSortParm"] = string.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
        ViewData["OwedSortParm"] = sortOrder == "owed" ? "owed_desc" : "owed";

        query = sortOrder switch
        {
            "title_desc" => query.OrderByDescending(l => l.Title),
            "owed" => query.OrderBy(l => l.TotalOwedEur),
            "owed_desc" => query.OrderByDescending(l => l.TotalOwedEur),
            _ => query.OrderBy(l => l.Title),
        };

        var totalCount = await query.CountAsync();
        var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

        return View(new LiabilityIndexViewModel
        {
            Liabilities = new PagedResult<Liability> { Items = items, PageNumber = pageNumber, PageSize = pageSize, TotalCount = totalCount },
            SearchString = searchString,
            LiabilityTypeFilter = liabilityTypeFilter,
            SortOrder = sortOrder
        });
    }
    [Authorize(Roles = "2")]
    public IActionResult Create() => View(new LiabilityFormViewModel());

    [HttpPost]
    [Authorize(Roles = "2")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LiabilityFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        long userId = long.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var item = new Liability { UserId = userId, Title = model.Title, LiabilityType = model.LiabilityType, TotalOwedEur = model.TotalOwedEur, InterestRate = model.InterestRate, MonthlyPaymentEur = model.MonthlyPaymentEur, DueDate = DateTime.SpecifyKind(model.DueDate, DateTimeKind.Utc), IsActive = model.IsActive };
        _context.Liabilities.Add(item);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "2")]
    public async Task<IActionResult> Edit(long? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Liabilities.FindAsync(id);
        if (item == null) return NotFound();
        return View(new LiabilityFormViewModel { Id = item.Id, Title = item.Title, LiabilityType = item.LiabilityType, TotalOwedEur = item.TotalOwedEur, InterestRate = item.InterestRate, MonthlyPaymentEur = item.MonthlyPaymentEur, DueDate = item.DueDate, IsActive = item.IsActive });
    }

    [HttpPost]
    [Authorize(Roles = "2")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, LiabilityFormViewModel model)
    {
        if (id != model.Id || !ModelState.IsValid) return View(model);
        var item = await _context.Liabilities.FindAsync(id);
        if (item == null) return NotFound();
        item.Title = model.Title; item.LiabilityType = model.LiabilityType; item.TotalOwedEur = model.TotalOwedEur; item.InterestRate = model.InterestRate; item.MonthlyPaymentEur = model.MonthlyPaymentEur; item.DueDate = DateTime.SpecifyKind(model.DueDate, DateTimeKind.Utc); item.IsActive = model.IsActive;
        _context.Update(item);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "2")]
    public async Task<IActionResult> Delete(long? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Liabilities.FirstOrDefaultAsync(m => m.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "2")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var item = await _context.Liabilities.FindAsync(id);
        if (item != null) { _context.Liabilities.Remove(item); await _context.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}