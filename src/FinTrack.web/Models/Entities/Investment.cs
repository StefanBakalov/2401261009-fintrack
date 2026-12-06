using System.ComponentModel.DataAnnotations;

namespace FinTrack.Web.Models.Entities;

public class Investment
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public User? User { get; set; }

    [Required, StringLength(100)]
    public string AssetName { get; set; } = string.Empty;

    [StringLength(30)]
    public string? Symbol { get; set; }

    [Required, StringLength(20)]
    public string AssetType { get; set; } = "STOCK";

    [Range(0, 1e10)]
    public decimal Quantity { get; set; }

    [Range(0, 9_999_999_999_999.99)]
    public decimal PurchasePriceEur { get; set; }

    [Range(0, 9_999_999_999_999.99)]
    public decimal CurrentPriceEur { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}