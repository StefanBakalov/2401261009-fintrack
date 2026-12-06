namespace FinTrack.Web.Models.Entities;

public static class DomainConstants
{
    public static readonly string[] AccountTypes = ["BANK", "CASH", "WALLET"];
    public static readonly string[] InvestmentTypes = ["STOCK", "ETF", "CRYPTO"];
    public static readonly string[] AssetCategories = ["REAL ESTATE", "VEHICLE", "VALUABLES"];
    public static readonly string[] LiabilityTypes = ["MORTGAGE", "LOAN", "DEBT"];
    public static readonly string[] TransactionTypes = ["INCOME", "EXPENSE"];
    public static readonly string[] TransactionCategories =
    [
        "SALARY", "FOOD", "HOUSING", "TRANSPORT", "UTILITIES",
        "SUBSCRIPTION", "HEALTH", "ENTERTAINMENT", "TRAVEL", "OTHER"
    ];
}