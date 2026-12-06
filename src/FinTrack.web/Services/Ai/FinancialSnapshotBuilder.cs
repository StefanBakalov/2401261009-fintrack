using FinTrack.Web.Data;
using FinTrack.Web.Services.Finance;
using Microsoft.EntityFrameworkCore;

namespace FinTrack.Web.Services.Ai;

public class FinancialSnapshotBuilder
{
    private readonly AppDbContext _context;

    public FinancialSnapshotBuilder(AppDbContext context) => _context = context;

    public async Task<(decimal NetWorth, decimal FreeLiquidity, decimal MonthlySavings)> BuildAsync(long userId)
    {
        var accounts = await _context.Accounts.Where(a => a.UserId == userId).ToListAsync();
        var investments = await _context.Investments.Where(i => i.UserId == userId).ToListAsync();
        var assets = await _context.PhysicalAssets.Where(a => a.UserId == userId).ToListAsync();
        var liabilities = await _context.Liabilities.Where(l => l.UserId == userId).ToListAsync();
        var transactions = await _context.Transactions.Where(t => t.UserId == userId).ToListAsync();

        var calc = new FinanceCalculator();

        var totalAssets = calc.CalculateTotalAssets(accounts, investments, assets);
        var totalLiabilities = calc.CalculateTotalLiabilities(liabilities);
        var netWorth = calc.CalculateNetWorth(totalAssets, totalLiabilities);

        var liquidAccounts = accounts.Where(a => a.AccountType != "WALLET").Sum(a => a.Balance);
        var monthlyDebtPayments = liabilities.Where(l => l.IsActive).Sum(l => l.MonthlyPaymentEur);
        var freeLiquidity = liquidAccounts - monthlyDebtPayments;

        var threeMonthsAgo = DateTime.UtcNow.AddMonths(-3);
        var recentTransactions = transactions.Where(t => t.ExecutedAt >= threeMonthsAgo).ToList();
        var income = recentTransactions.Where(t => t.TransactionType == "INCOME").Sum(t => t.Amount);
        var expenses = recentTransactions.Where(t => t.TransactionType == "EXPENSE").Sum(t => t.Amount);
        var monthlySavings = (income - expenses) / 3m;

        return (netWorth, freeLiquidity, Math.Max(0, monthlySavings));
    }
}