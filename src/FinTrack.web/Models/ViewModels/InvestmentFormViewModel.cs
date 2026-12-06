using System.ComponentModel.DataAnnotations;

namespace FinTrack.Web.Models.ViewModels;

public class InvestmentFormViewModel
{
    public long Id { get; set; }

    [Required]
    public string AssetType { get; set; } = "STOCK";

    [Required(ErrorMessage = "You must select a valid ticker symbol.")]
    public string Symbol { get; set; } = string.Empty;

    [Required]
    [Range(0.00000001, 10000000000, ErrorMessage = "Quantity must be greater than 0.")]
    public decimal Quantity { get; set; }

    public bool IsActive { get; set; } = true;
}