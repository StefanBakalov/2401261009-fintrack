using System.ComponentModel.DataAnnotations;

namespace FinTrack.Web.Models.Entities;

public class Liability
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public User? User { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string LiabilityType { get; set; } = "LOAN";

    [Range(0, 9_999_999_999_999.99)]
    public decimal TotalOwedEur { get; set; }

    [Range(0, 100)]
    public decimal InterestRate { get; set; }

    [Range(0, 9_999_999_999_999.99)]
    public decimal MonthlyPaymentEur { get; set; }

    public bool IsActive { get; set; } = true;

    [Required]
    public DateTime DueDate { get; set; }
}