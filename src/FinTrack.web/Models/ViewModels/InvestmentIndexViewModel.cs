using FinTrack.Web.Models.Entities;
namespace FinTrack.Web.Models.ViewModels;
public class InvestmentIndexViewModel
{
    public PagedResult<Investment> Investments { get; set; } = new();
    public string? SearchString { get; set; }
    public string? AssetTypeFilter { get; set; }
    public string? SortOrder { get; set; }
}