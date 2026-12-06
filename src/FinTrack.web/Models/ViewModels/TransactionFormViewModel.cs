using System.ComponentModel.DataAnnotations;

namespace FinTrack.Web.Models.ViewModels;

public class TransactionFormViewModel
{
    public long Id { get; set; }
    public long? AccountId { get; set; }
    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;
    [Required]
    public string Category { get; set; } = "OTHER";
    [Required]
    public string TransactionType { get; set; } = "EXPENSE";
    [Range(0.01, 9999999999999.99)]
    public decimal Amount { get; set; }
    [Required]
    public DateTime ExecutedAt { get; set; } = DateTime.UtcNow;
    public bool IsRecurring { get; set; }
}