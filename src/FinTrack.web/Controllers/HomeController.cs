using FinTrack.web.Models;
using FinTrack.Web.Data;
using FinTrack.Web.Models;
using FinTrack.Web.Models.ViewModels;
using FinTrack.Web.Services.External;
using FinTrack.Web.Services.Finance;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace FinTrack.Web.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;
    private readonly PriceUpdateService _priceUpdateService;

    public HomeController(AppDbContext context, PriceUpdateService priceUpdateService)
    {
        _context = context;
        _priceUpdateService = priceUpdateService;
    }

    public async Task<IActionResult> Index()
    {
        var demoUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == "demo@fintrack.local");

        if (demoUser == null)
        {
            return View(new DashboardViewModel());
        }

        long userId = demoUser.Id;

        var accounts = await _context.Accounts.Where(a => a.UserId == userId).ToListAsync();
        var investments = await _context.Investments.Where(i => i.UserId == userId).ToListAsync();
        var assets = await _context.PhysicalAssets.Where(a => a.UserId == userId).ToListAsync();
        var liabilities = await _context.Liabilities.Where(l => l.UserId == userId).ToListAsync();

        var calculator = new FinanceCalculator();

        var totalAssets = calculator.CalculateTotalAssets(accounts, investments, assets);
        var totalLiabilities = calculator.CalculateTotalLiabilities(liabilities);
        var netWorth = calculator.CalculateNetWorth(totalAssets, totalLiabilities);

        var viewModel = new DashboardViewModel
        {
            TotalAssets = totalAssets,
            TotalLiabilities = totalLiabilities,
            NetWorth = netWorth
        };

        return View(viewModel);
    }

    [HttpPost]
    [Authorize(Roles = "2")]
    public async Task<IActionResult> RefreshPrices()
    {
        var result = await _priceUpdateService.RefreshPricesAsync();
        TempData["Message"] = result;
        return RedirectToAction(nameof(Index));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}