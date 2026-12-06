using FinTrack.Web.Data;
using FinTrack.Web.Models.Entities;
using FinTrack.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinTrack.Web.Controllers;

public class AccountsController : Controller
{
    private readonly AppDbContext _context;

    public AccountsController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string sortOrder, string searchString, string accountTypeFilter, int pageNumber = 1, int pageSize = 10)
    {
        long userId = 1;
        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            userId = long.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        }
        else
        {
            var demoUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == "demo@fintrack.local");
            if (demoUser != null) userId = demoUser.Id;
        }

        var isAdmin = User.IsInRole("2");
        var query = _context.Accounts.AsNoTracking().AsQueryable();

        if (!isAdmin)
        {
            query = query.Where(a => a.UserId == userId);
        }

        if (!string.IsNullOrEmpty(searchString))
        {
            query = query.Where(a => EF.Functions.ILike(a.Name, $"%{searchString}%"));
        }

        if (!string.IsNullOrEmpty(accountTypeFilter))
        {
            query = query.Where(a => a.AccountType == accountTypeFilter);
        }

        ViewData["CurrentSort"] = sortOrder;
        ViewData["NameSortParm"] = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
        ViewData["BalanceSortParm"] = sortOrder == "balance" ? "balance_desc" : "balance";
        ViewData["DateSortParm"] = sortOrder == "date" ? "date_desc" : "date";

        query = sortOrder switch
        {
            "name_desc" => query.OrderByDescending(a => a.Name),
            "balance" => query.OrderBy(a => a.Balance),
            "balance_desc" => query.OrderByDescending(a => a.Balance),
            "date" => query.OrderBy(a => a.CreatedAt),
            "date_desc" => query.OrderByDescending(a => a.CreatedAt),
            _ => query.OrderBy(a => a.Name),
        };

        var totalCount = await query.CountAsync();
        var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

        var viewModel = new AccountIndexViewModel
        {
            Accounts = new PagedResult<Account>
            {
                Items = items,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            },
            SearchString = searchString,
            AccountTypeFilter = accountTypeFilter,
            SortOrder = sortOrder
        };

        return View(viewModel);
    }

    [Authorize(Roles = "2")] 
    public IActionResult Create()
    {
        return View(new AccountFormViewModel());
    }

    [HttpPost]
    [Authorize(Roles = "2")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AccountFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        long userId = long.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

        var account = new Account
        {
            UserId = userId,
            Name = model.Name,
            AccountType = model.AccountType,
            Balance = model.Balance,
            IsIncludedInNetWorth = model.IsIncludedInNetWorth
        };

        _context.Accounts.Add(account);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "2")]
    public async Task<IActionResult> Edit(long? id)
    {
        if (id == null) return NotFound();

        var account = await _context.Accounts.FindAsync(id);
        if (account == null) return NotFound();

        var model = new AccountFormViewModel
        {
            Id = account.Id,
            Name = account.Name,
            AccountType = account.AccountType,
            Balance = account.Balance,
            IsIncludedInNetWorth = account.IsIncludedInNetWorth
        };

        return View(model);
    }

    [HttpPost]
    [Authorize(Roles = "2")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, AccountFormViewModel model)
    {
        if (id != model.Id) return NotFound();
        if (!ModelState.IsValid) return View(model);

        var account = await _context.Accounts.FindAsync(id);
        if (account == null) return NotFound();

        account.Name = model.Name;
        account.AccountType = model.AccountType;
        account.Balance = model.Balance;
        account.IsIncludedInNetWorth = model.IsIncludedInNetWorth;

        _context.Update(account);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "2")]
    public async Task<IActionResult> Delete(long? id)
    {
        if (id == null) return NotFound();

        var account = await _context.Accounts.FirstOrDefaultAsync(m => m.Id == id);
        if (account == null) return NotFound();

        return View(account);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "2")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var account = await _context.Accounts.FindAsync(id);
        if (account != null)
        {
            _context.Accounts.Remove(account);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}