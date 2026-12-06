using System.ComponentModel.DataAnnotations;

namespace FinTrack.Web.Models.Entities;

public class Account
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public User? User { get; set; }

    [Required, StringLength(50)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string AccountType { get; set; } = "BANK";

    [Required, StringLength(3)]
    public string Currency { get; set; } = "EUR";

    [Range(-9_999_999_999_999.99, 9_999_999_999_999.99)]
    public decimal Balance { get; set; }

    public bool IsIncludedInNetWorth { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}