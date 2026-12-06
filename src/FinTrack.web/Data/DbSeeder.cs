using FinTrack.Web.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FinTrack.Web.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        await context.Database.MigrateAsync();

        if (await context.Users.AnyAsync()) return;

        // 1. Users
        var hasher = new PasswordHasher<User>();
        var demoUser = new User
        {
            Email = "demo@fintrack.local",
            FullName = "Demo User",
            RoleLevel = 0,
            BaseCurrency = "EUR",
            IsActive = true
        };
        demoUser.PasswordHash = hasher.HashPassword(demoUser, "Demo123!");

        var adminUser = new User
        {
            Email = "admin@fintrack.local",
            FullName = "Admin User",
            RoleLevel = 2,
            BaseCurrency = "EUR",
            IsActive = true
        };
        adminUser.PasswordHash = hasher.HashPassword(adminUser, "Admin123!");

        context.Users.AddRange(demoUser, adminUser);
        await context.SaveChangesAsync();

        // 2. Accounts
        var accounts = new List<Account>
        {
            new() { UserId = demoUser.Id, Name = "Revolut", AccountType = "BANK", Balance = 4200.00m },
            new() { UserId = demoUser.Id, Name = "DSK Checking", AccountType = "BANK", Balance = 6000.00m },
            new() { UserId = demoUser.Id, Name = "Wallet Cash", AccountType = "CASH", Balance = 800.00m }
        };
        context.Accounts.AddRange(accounts);

        // 3. Investments
        var investments = new List<Investment>
        {
            new() { UserId = demoUser.Id, AssetName = "S&P 500 ETF", Symbol = "SPY", AssetType = "ETF", Quantity = 120m, PurchasePriceEur = 80m, CurrentPriceEur = 85.00m },
            new() { UserId = demoUser.Id, AssetName = "Apple", Symbol = "AAPL", AssetType = "STOCK", Quantity = 30m, PurchasePriceEur = 180m, CurrentPriceEur = 200.00m },
            new() { UserId = demoUser.Id, AssetName = "Bitcoin", Symbol = "BTC", AssetType = "CRYPTO", Quantity = 0.25m, PurchasePriceEur = 60000m, CurrentPriceEur = 70000.00m }
        };
        context.Investments.AddRange(investments);

        // 4. Assets
        var assets = new List<PhysicalAsset>
        {
            new() { UserId = demoUser.Id, Title = "Apartment in Sofia", AssetCategory = "REAL ESTATE", EstimatedValueEur = 220000.00m, OwnershipPercentage = 100 },
            new() { UserId = demoUser.Id, Title = "Car", AssetCategory = "VEHICLE", EstimatedValueEur = 25375.00m, OwnershipPercentage = 80 }
        };
        context.PhysicalAssets.AddRange(assets);

        // 5. Liabilities
        var liabilities = new List<Liability>
        {
            new() { UserId = demoUser.Id, Title = "Mortgage", LiabilityType = "MORTGAGE", TotalOwedEur = 32000.00m, InterestRate = 3.5m, MonthlyPaymentEur = 450m, DueDate = DateTime.UtcNow.AddYears(10) },
            new() { UserId = demoUser.Id, Title = "Car loan", LiabilityType = "LOAN", TotalOwedEur = 6000.00m, InterestRate = 5m, MonthlyPaymentEur = 200m, DueDate = DateTime.UtcNow.AddYears(3) },
            new() { UserId = demoUser.Id, Title = "Debt to friend", LiabilityType = "DEBT", TotalOwedEur = 1200.00m, InterestRate = 0m, MonthlyPaymentEur = 100m, DueDate = DateTime.UtcNow.AddMonths(12) }
        };
        context.Liabilities.AddRange(liabilities);

        // SAVE HERE to generate IDs for accounts, investments, etc.
        await context.SaveChangesAsync();

        // 6. Transactions (now accounts[0].Id will have the correct database ID)
        var transactions = new List<Transaction>
        {
            new() { UserId = demoUser.Id, AccountId = accounts[0].Id, Title = "Salary", Category = "SALARY", TransactionType = "INCOME", Amount = 4000.00m, ExecutedAt = DateTime.UtcNow.AddDays(-5) },
            new() { UserId = demoUser.Id, AccountId = accounts[0].Id, Title = "Apartment rent", Category = "HOUSING", TransactionType = "EXPENSE", Amount = 650.00m, ExecutedAt = DateTime.UtcNow.AddDays(-4) },
            new() { UserId = demoUser.Id, AccountId = accounts[0].Id, Title = "Netflix", Category = "SUBSCRIPTION", TransactionType = "EXPENSE", Amount = 13.99m, IsRecurring = true, ExecutedAt = DateTime.UtcNow.AddDays(-3) }
        };
        context.Transactions.AddRange(transactions);

        await context.SaveChangesAsync();
    }
}