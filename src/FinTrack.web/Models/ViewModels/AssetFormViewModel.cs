using System.ComponentModel.DataAnnotations;

namespace FinTrack.Web.Models.ViewModels;

public class AssetFormViewModel
{
    public long Id { get; set; }
    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;
    [Required]
    public string AssetCategory { get; set; } = "REAL ESTATE";
    [Range(0, 9999999999999.99)]
    public decimal EstimatedValueEur { get; set; }
    [Range(1, 100)]
    public int OwnershipPercentage { get; set; } = 100;
    public bool IsInsured { get; set; }
}