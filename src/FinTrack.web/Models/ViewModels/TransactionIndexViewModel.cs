using FinTrack.Web.Models.Entities;

namespace FinTrack.Web.Models.ViewModels;

public class TransactionIndexViewModel
{
    public PagedResult<Transaction> Transactions { get; set; } = new();
    public string? SearchString { get; set; }
    public string? TransactionTypeFilter { get; set; }
    public string? SortOrder { get; set; }
}