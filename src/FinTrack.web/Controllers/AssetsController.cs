using FinTrack.Web.Data;
using FinTrack.Web.Models.Entities;
using FinTrack.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinTrack.Web.Controllers;

public class AssetsController : Controller
{
    private readonly AppDbContext _context;
    public AssetsController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index(string sortOrder, string searchString, string assetCategoryFilter, int pageNumber = 1, int pageSize = 10)
    {
        long userId = User.Identity!.IsAuthenticated ? long.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value) : 1;
        var isAdmin = User.IsInRole("2");
        var query = _context.PhysicalAssets.AsNoTracking().AsQueryable();

        if (!isAdmin) query = query.Where(a => a.UserId == userId);

        if (!string.IsNullOrEmpty(searchString)) query = query.Where(a => EF.Functions.ILike(a.Title, $"%{searchString}%"));
        if (!string.IsNullOrEmpty(assetCategoryFilter)) query = query.Where(a => a.AssetCategory == assetCategoryFilter);

        ViewData["CurrentSort"] = sortOrder;
        ViewData["TitleSortParm"] = string.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
        ViewData["ValueSortParm"] = sortOrder == "value" ? "value_desc" : "value";

        query = sortOrder switch
        {
            "title_desc" => query.OrderByDescending(a => a.Title),
            "value" => query.OrderBy(a => a.EstimatedValueEur),
            "value_desc" => query.OrderByDescending(a => a.EstimatedValueEur),
            _ => query.OrderBy(a => a.Title),
        };

        var totalCount = await query.CountAsync();
        var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

        return View(new AssetIndexViewModel
        {
            Assets = new PagedResult<PhysicalAsset> { Items = items, PageNumber = pageNumber, PageSize = pageSize, TotalCount = totalCount },
            SearchString = searchString,
            AssetCategoryFilter = assetCategoryFilter,
            SortOrder = sortOrder
        });
    }
    [Authorize(Roles = "2")]
    public IActionResult Create() => View(new AssetFormViewModel());

    [HttpPost]
    [Authorize(Roles = "2")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AssetFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        long userId = long.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var item = new PhysicalAsset { UserId = userId, Title = model.Title, AssetCategory = model.AssetCategory, EstimatedValueEur = model.EstimatedValueEur, OwnershipPercentage = model.OwnershipPercentage, IsInsured = model.IsInsured };
        _context.PhysicalAssets.Add(item);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "2")]
    public async Task<IActionResult> Edit(long? id)
    {
        if (id == null) return NotFound();
        var item = await _context.PhysicalAssets.FindAsync(id);
        if (item == null) return NotFound();
        return View(new AssetFormViewModel { Id = item.Id, Title = item.Title, AssetCategory = item.AssetCategory, EstimatedValueEur = item.EstimatedValueEur, OwnershipPercentage = item.OwnershipPercentage, IsInsured = item.IsInsured });
    }

    [HttpPost]
    [Authorize(Roles = "2")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, AssetFormViewModel model)
    {
        if (id != model.Id || !ModelState.IsValid) return View(model);
        var item = await _context.PhysicalAssets.FindAsync(id);
        if (item == null) return NotFound();
        item.Title = model.Title; item.AssetCategory = model.AssetCategory; item.EstimatedValueEur = model.EstimatedValueEur; item.OwnershipPercentage = model.OwnershipPercentage; item.IsInsured = model.IsInsured;
        _context.Update(item);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "2")]
    public async Task<IActionResult> Delete(long? id)
    {
        if (id == null) return NotFound();
        var item = await _context.PhysicalAssets.FirstOrDefaultAsync(m => m.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "2")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var item = await _context.PhysicalAssets.FindAsync(id);
        if (item != null) { _context.PhysicalAssets.Remove(item); await _context.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}