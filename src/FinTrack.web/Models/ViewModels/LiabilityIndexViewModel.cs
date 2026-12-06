using FinTrack.Web.Models.Entities;

namespace FinTrack.Web.Models.ViewModels;

public class LiabilityIndexViewModel
{
    public PagedResult<Liability> Liabilities { get; set; } = new();
    public string? SearchString { get; set; }
    public string? LiabilityTypeFilter { get; set; }
    public string? SortOrder { get; set; }
}