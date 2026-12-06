using FinTrack.Web.Data;
using FinTrack.Web.Models.Entities;
using FinTrack.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinTrack.Web.Controllers;

public class TransactionsController : Controller
{
    private readonly AppDbContext _context;
    public TransactionsController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index(string sortOrder, string searchString, string transactionTypeFilter, int pageNumber = 1, int pageSize = 10)
    {
        long userId = User.Identity!.IsAuthenticated ? long.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value) : 1;
        var isAdmin = User.IsInRole("2");
        var query = _context.Transactions.AsNoTracking().AsQueryable();

        if (!isAdmin) query = query.Where(t => t.UserId == userId);

        if (!string.IsNullOrEmpty(searchString)) query = query.Where(t => EF.Functions.ILike(t.Title, $"%{searchString}%"));
        if (!string.IsNullOrEmpty(transactionTypeFilter)) query = query.Where(t => t.TransactionType == transactionTypeFilter);

        ViewData["CurrentSort"] = sortOrder;
        ViewData["DateSortParm"] = string.IsNullOrEmpty(sortOrder) ? "date_asc" : "";
        ViewData["AmountSortParm"] = sortOrder == "amount" ? "amount_desc" : "amount";

        query = sortOrder switch
        {
            "date_asc" => query.OrderBy(t => t.ExecutedAt),
            "amount" => query.OrderBy(t => t.Amount),
            "amount_desc" => query.OrderByDescending(t => t.Amount),
            _ => query.OrderByDescending(t => t.ExecutedAt), // Default: newest first
        };

        var totalCount = await query.CountAsync();
        var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

        return View(new TransactionIndexViewModel
        {
            Transactions = new PagedResult<Transaction> { Items = items, PageNumber = pageNumber, PageSize = pageSize, TotalCount = totalCount },
            SearchString = searchString,
            TransactionTypeFilter = transactionTypeFilter,
            SortOrder = sortOrder
        });
    }

    [Authorize(Roles = "2")]
    public async Task<IActionResult> Create()
    {
        long userId = long.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        ViewBag.Accounts = await _context.Accounts.Where(a => a.UserId == userId).ToListAsync();
        return View(new TransactionFormViewModel());
    }

    [HttpPost]
    [Authorize(Roles = "2")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TransactionFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            long uid = long.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
            ViewBag.Accounts = await _context.Accounts.Where(a => a.UserId == uid).ToListAsync();
            return View(model);
        }
        long userId = long.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var item = new Transaction
        {
            UserId = userId,
            AccountId = model.AccountId,
            Title = model.Title,
            Category = model.Category,
            TransactionType = model.TransactionType,
            Amount = model.Amount,
            ExecutedAt = DateTime.SpecifyKind(model.ExecutedAt, DateTimeKind.Utc), // FIX APPLIED HERE
            IsRecurring = model.IsRecurring
        };
        _context.Transactions.Add(item);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "2")]
    public async Task<IActionResult> Edit(long? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Transactions.FindAsync(id);
        if (item == null) return NotFound();
        long userId = long.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        ViewBag.Accounts = await _context.Accounts.Where(a => a.UserId == userId).ToListAsync();
        return View(new TransactionFormViewModel { Id = item.Id, AccountId = item.AccountId, Title = item.Title, Category = item.Category, TransactionType = item.TransactionType, Amount = item.Amount, ExecutedAt = item.ExecutedAt, IsRecurring = item.IsRecurring });
    }

    [HttpPost]
    [Authorize(Roles = "2")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, TransactionFormViewModel model)
    {
        if (id != model.Id || !ModelState.IsValid)
        {
            long uid = long.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
            ViewBag.Accounts = await _context.Accounts.Where(a => a.UserId == uid).ToListAsync();
            return View(model);
        }
        var item = await _context.Transactions.FindAsync(id);
        if (item == null) return NotFound();
        item.AccountId = model.AccountId;
        item.Title = model.Title;
        item.Category = model.Category;
        item.TransactionType = model.TransactionType;
        item.Amount = model.Amount;
        item.ExecutedAt = DateTime.SpecifyKind(model.ExecutedAt, DateTimeKind.Utc); // FIX APPLIED HERE
        item.IsRecurring = model.IsRecurring;
        _context.Update(item);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "2")]
    public async Task<IActionResult> Delete(long? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Transactions.FirstOrDefaultAsync(m => m.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "2")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var item = await _context.Transactions.FindAsync(id);
        if (item != null) { _context.Transactions.Remove(item); await _context.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}