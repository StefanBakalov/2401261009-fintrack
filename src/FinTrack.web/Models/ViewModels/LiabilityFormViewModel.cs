using System.ComponentModel.DataAnnotations;

namespace FinTrack.Web.Models.ViewModels;

public class LiabilityFormViewModel
{
    public long Id { get; set; }
    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;
    [Required]
    public string LiabilityType { get; set; } = "LOAN";
    [Range(0, 9999999999999.99)]
    public decimal TotalOwedEur { get; set; }
    [Range(0, 100)]
    public decimal InterestRate { get; set; }
    [Range(0, 9999999999999.99)]
    public decimal MonthlyPaymentEur { get; set; }
    [Required]
    public DateTime DueDate { get; set; } = DateTime.UtcNow.AddYears(1);
    public bool IsActive { get; set; } = true;
}