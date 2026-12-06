using FinTrack.Web.Models.Entities;

namespace FinTrack.Web.Services.Finance;

public class FinanceCalculator
{
    public decimal CalculateTotalAccounts(IEnumerable<Account> accounts)
    {
        return accounts
            .Where(a => a.IsIncludedInNetWorth)
            .Sum(a => a.Balance);
    }


    public decimal CalculateTotalInvestments(IEnumerable<Investment> investments)
    {
        return investments
            .Where(i => i.IsActive)
            .Sum(i => i.Quantity * i.CurrentPriceEur);
    }

    public decimal CalculateTotalPhysicalAssets(IEnumerable<PhysicalAsset> assets)
    {
        return assets
            .Sum(a => a.EstimatedValueEur * (a.OwnershipPercentage / 100m));
    }

    public decimal CalculateTotalAssets(
        IEnumerable<Account> accounts,
        IEnumerable<Investment> investments,
        IEnumerable<PhysicalAsset> assets)
    {
        return CalculateTotalAccounts(accounts)
             + CalculateTotalInvestments(investments)
             + CalculateTotalPhysicalAssets(assets);
    }

    public decimal CalculateTotalLiabilities(IEnumerable<Liability> liabilities)
    {
        return liabilities
            .Where(l => l.IsActive)
            .Sum(l => l.TotalOwedEur);
    }

    public decimal CalculateNetWorth(decimal totalAssets, decimal totalLiabilities)
    {
        return totalAssets - totalLiabilities;
    }
}