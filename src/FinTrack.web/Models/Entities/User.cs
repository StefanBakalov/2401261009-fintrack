using System.ComponentModel.DataAnnotations;

namespace FinTrack.Web.Models.Entities;

public class User
{
    public long Id { get; set; }

    [Required, StringLength(100), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(255)]
    public string PasswordHash { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string FullName { get; set; } = string.Empty;

    [Range(0, 2)]
    public int RoleLevel { get; set; } = 1;

    [Required, StringLength(3)]
    public string BaseCurrency { get; set; } = "EUR";

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Account> Accounts { get; set; } = new List<Account>();
    public ICollection<Investment> Investments { get; set; } = new List<Investment>();
    public ICollection<PhysicalAsset> PhysicalAssets { get; set; } = new List<PhysicalAsset>();
    public ICollection<Liability> Liabilities { get; set; } = new List<Liability>();
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}