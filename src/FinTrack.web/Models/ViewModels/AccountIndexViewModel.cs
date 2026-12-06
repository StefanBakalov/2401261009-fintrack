using FinTrack.Web.Models.Entities;

namespace FinTrack.Web.Models.ViewModels;

public class AccountIndexViewModel
{
    public PagedResult<Account> Accounts { get; set; } = new();

    public string? SearchString { get; set; }
    public string? AccountTypeFilter { get; set; }

    public string? SortOrder { get; set; }
}