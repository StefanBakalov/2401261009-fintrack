using FinTrack.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace FinTrack.Web.Services.External;

public class PriceUpdateService
{
    private readonly AppDbContext _context;
    private readonly CoinGeckoClient _coinGecko;
    private readonly FinnhubClient _finnhub;

    public PriceUpdateService(AppDbContext context, CoinGeckoClient coinGecko, FinnhubClient finnhub)
    {
        _context = context;
        _coinGecko = coinGecko;
        _finnhub = finnhub;
    }

    public async Task<string> RefreshPricesAsync()
    {
        var investments = await _context.Investments.Where(i => i.IsActive).ToListAsync();
        int updatedCount = 0;

        foreach (var inv in investments)
        {
            if (string.IsNullOrWhiteSpace(inv.Symbol)) continue;

            decimal? newPrice = null;

            if (inv.AssetType == "CRYPTO")
            {
                newPrice = await _coinGecko.GetCryptoPriceAsync(inv.Symbol);
            }
            else if (inv.AssetType == "STOCK" || inv.AssetType == "ETF")
            {
                newPrice = await _finnhub.GetStockPriceAsync(inv.Symbol);
            }

            if (newPrice.HasValue && newPrice.Value > 0)
            {
                inv.CurrentPriceEur = newPrice.Value;
                inv.UpdatedAt = DateTime.UtcNow;
                updatedCount++;
            }
        }

        await _context.SaveChangesAsync();
        return $"Successfully updated {updatedCount} prices.";
    }

    public async Task CheckAndRefreshPricesAsync()
    {
        var latestUpdate = await _context.Investments
            .Where(i => i.IsActive && i.Symbol != null)
            .OrderByDescending(i => i.UpdatedAt)
            .Select(i => i.UpdatedAt)
            .FirstOrDefaultAsync();

        if (latestUpdate == default || latestUpdate < DateTime.UtcNow.AddHours(-24))
        {
            await RefreshPricesAsync();
        }
    }
}