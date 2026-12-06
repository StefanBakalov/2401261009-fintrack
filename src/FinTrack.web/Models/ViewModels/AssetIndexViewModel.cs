using FinTrack.Web.Models.Entities;

namespace FinTrack.Web.Models.ViewModels;

public class AssetIndexViewModel
{
    public PagedResult<PhysicalAsset> Assets { get; set; } = new();
    public string? SearchString { get; set; }
    public string? AssetCategoryFilter { get; set; }
    public string? SortOrder { get; set; }
}