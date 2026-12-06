using FinTrack.Web.Data;
using FinTrack.Web.Models.Entities;
using FinTrack.Web.Models.ViewModels;
using FinTrack.Web.Services.External;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinTrack.Web.Controllers;

public class InvestmentsController : Controller
{
    private readonly AppDbContext _context;
    public InvestmentsController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index(string sortOrder, string searchString, string assetTypeFilter, int pageNumber = 1, int pageSize = 10)
    {
        long userId = User.Identity!.IsAuthenticated ? long.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value) : 1;
        var isAdmin = User.IsInRole("2");
        var query = _context.Investments.AsNoTracking().AsQueryable();

        if (!isAdmin) query = query.Where(i => i.UserId == userId);

        if (!string.IsNullOrEmpty(searchString)) query = query.Where(i => EF.Functions.ILike(i.AssetName, $"%{searchString}%"));
        if (!string.IsNullOrEmpty(assetTypeFilter)) query = query.Where(i => i.AssetType == assetTypeFilter);

        ViewData["CurrentSort"] = sortOrder;
        ViewData["NameSortParm"] = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
        ViewData["ValueSortParm"] = sortOrder == "value" ? "value_desc" : "value";

        query = sortOrder switch
        {
            "name_desc" => query.OrderByDescending(i => i.AssetName),
            "value" => query.OrderBy(i => i.Quantity * i.CurrentPriceEur),
            "value_desc" => query.OrderByDescending(i => i.Quantity * i.CurrentPriceEur),
            _ => query.OrderBy(i => i.AssetName),
        };

        var totalCount = await query.CountAsync();
        var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

        return View(new InvestmentIndexViewModel
        {
            Investments = new PagedResult<Investment> { Items = items, PageNumber = pageNumber, PageSize = pageSize, TotalCount = totalCount },
            SearchString = searchString,
            AssetTypeFilter = assetTypeFilter,
            SortOrder = sortOrder
        });
    }

    // GET: Investments/Create
    [Authorize(Roles = "2")]
    public IActionResult Create() => View(new InvestmentFormViewModel());

    // POST: Investments/Create
    [HttpPost]
    [Authorize(Roles = "2")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(InvestmentFormViewModel model, [FromServices] CoinGeckoClient coinGecko, [FromServices] FinnhubClient finnhub)
    {
        if (!ModelState.IsValid) return View(model);

        // 1. Fetch the live price based on the selected symbol
        decimal? fetchedPrice = null;
        if (model.AssetType == "CRYPTO")
            fetchedPrice = await coinGecko.GetCryptoPriceAsync(model.Symbol);
        else
            fetchedPrice = await finnhub.GetStockPriceAsync(model.Symbol);

        if (fetchedPrice == null || fetchedPrice <= 0)
        {
            ModelState.AddModelError("Symbol", "Could not fetch price for this ticker. Please try again or select a different one.");
            return View(model);
        }

        long userId = long.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

        // 2. Map to entity. AssetName is set to Symbol for simplicity.
        var item = new Investment
        {
            UserId = userId,
            AssetName = model.Symbol,
            Symbol = model.Symbol,
            AssetType = model.AssetType,
            Quantity = model.Quantity,
            PurchasePriceEur = fetchedPrice.Value, // Set both to fetched price
            CurrentPriceEur = fetchedPrice.Value,
            IsActive = model.IsActive,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Investments.Add(item);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: Investments/Edit/5
    [Authorize(Roles = "2")]
    public async Task<IActionResult> Edit(long? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Investments.FindAsync(id);
        if (item == null) return NotFound();

        return View(new InvestmentFormViewModel
        {
            Id = item.Id,
            AssetType = item.AssetType,
            Symbol = item.Symbol ?? "",
            Quantity = item.Quantity,
            IsActive = item.IsActive
        });
    }

    // POST: Investments/Edit/5
    [HttpPost]
    [Authorize(Roles = "2")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, InvestmentFormViewModel model)
    {
        if (id != model.Id || !ModelState.IsValid) return View(model);

        var item = await _context.Investments.FindAsync(id);
        if (item == null) return NotFound();

        item.Quantity = model.Quantity;
        item.IsActive = model.IsActive;

        _context.Update(item);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "2")]
    public async Task<IActionResult> Delete(long? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Investments.FirstOrDefaultAsync(m => m.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "2")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var item = await _context.Investments.FindAsync(id);
        if (item != null) { _context.Investments.Remove(item); await _context.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}