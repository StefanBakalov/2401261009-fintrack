using System.ComponentModel.DataAnnotations;

namespace FinTrack.Web.Models.Entities;

public class Transaction
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public User? User { get; set; }

    public long? AccountId { get; set; }
    public Account? Account { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string Category { get; set; } = "OTHER";

    [Required, StringLength(20)]
    public string TransactionType { get; set; } = "EXPENSE";

    [Range(0.01, 9_999_999_999_999.99)]
    public decimal Amount { get; set; }

    [Required, StringLength(3)]
    public string Currency { get; set; } = "EUR";

    public bool IsRecurring { get; set; }

    public DateTime ExecutedAt { get; set; } = DateTime.UtcNow;
}