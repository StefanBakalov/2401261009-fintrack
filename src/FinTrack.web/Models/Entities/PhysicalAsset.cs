using System.ComponentModel.DataAnnotations;

namespace FinTrack.Web.Models.Entities;

public class PhysicalAsset
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public User? User { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string AssetCategory { get; set; } = "REAL ESTATE";

    [Range(0, 9_999_999_999_999.99)]
    public decimal EstimatedValueEur { get; set; }

    [Range(1, 100)]
    public int OwnershipPercentage { get; set; } = 100;

    public bool IsInsured { get; set; }

    public DateTime AcquiredAt { get; set; } = DateTime.UtcNow;
}