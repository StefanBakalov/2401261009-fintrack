using FinTrack.Web.Models.Entities;
using FinTrack.Web.Services.Finance;
using System.Security.Principal;
using Xunit;

namespace FinTrack.Tests;

public class FinanceCalculatorTests
{
    private readonly FinanceCalculator _calculator = new();

    [Fact]
    public void CalculateNetWorth_UsingSeedData_Returns_245800()
    {
        // Arrange (The exact data from Appendix C of the spec)
        var accounts = new List<Account>
        {
            new() { Balance = 4200.00m, IsIncludedInNetWorth = true },
            new() { Balance = 6000.00m, IsIncludedInNetWorth = true },
            new() { Balance = 800.00m, IsIncludedInNetWorth = true }
        };

        var investments = new List<Investment>
        {
            new() { Quantity = 120m, CurrentPriceEur = 85.00m, IsActive = true },
            new() { Quantity = 30m, CurrentPriceEur = 200.00m, IsActive = true },
            new() { Quantity = 0.25m, CurrentPriceEur = 70000.00m, IsActive = true }
        };

        var assets = new List<PhysicalAsset>
        {
            new() { EstimatedValueEur = 220000.00m, OwnershipPercentage = 100 },
            new() { EstimatedValueEur = 25375.00m, OwnershipPercentage = 80 }
        };

        var liabilities = new List<Liability>
        {
            new() { TotalOwedEur = 32000.00m, IsActive = true },
            new() { TotalOwedEur = 6000.00m, IsActive = true },
            new() { TotalOwedEur = 1200.00m, IsActive = true }
        };

        // Act
        var totalAssets = _calculator.CalculateTotalAssets(accounts, investments, assets);
        var totalLiabilities = _calculator.CalculateTotalLiabilities(liabilities);
        var netWorth = _calculator.CalculateNetWorth(totalAssets, totalLiabilities);

        // Assert
        Assert.Equal(285000.00m, totalAssets);      // Expected Total Assets
        Assert.Equal(39200.00m, totalLiabilities);  // Expected Liabilities
        Assert.Equal(245800.00m, netWorth);         // Expected Net Worth
    }

    [Fact]
    public void CalculateTotalPhysicalAssets_AppliesOwnershipPercentage()
    {
        // Arrange
        var assets = new List<PhysicalAsset>
        {
            new() { EstimatedValueEur = 10000.00m, OwnershipPercentage = 50 } // 50% of 10,000
        };

        // Act
        var result = _calculator.CalculateTotalPhysicalAssets(assets);

        // Assert
        Assert.Equal(5000.00m, result);
    }

    [Fact]
    public void CalculateNetWorth_ExcludesInactiveLiabilities_And_ExcludedAccounts()
    {
        // Arrange
        var accounts = new List<Account>
        {
            new() { Balance = 1000.00m, IsIncludedInNetWorth = true },
            new() { Balance = 500.00m, IsIncludedInNetWorth = false } // Should be ignored
        };

        var liabilities = new List<Liability>
        {
            new() { TotalOwedEur = 2000.00m, IsActive = true },
            new() { TotalOwedEur = 5000.00m, IsActive = false } // Should be ignored
        };

        // Act
        var totalAssets = _calculator.CalculateTotalAssets(accounts, [], []);
        var totalLiabilities = _calculator.CalculateTotalLiabilities(liabilities);
        var netWorth = _calculator.CalculateNetWorth(totalAssets, totalLiabilities);

        // Assert
        Assert.Equal(1000.00m, totalAssets);
        Assert.Equal(2000.00m, totalLiabilities);
        Assert.Equal(-1000.00m, netWorth);
    }
}