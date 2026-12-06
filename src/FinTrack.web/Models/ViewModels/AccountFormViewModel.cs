using System.ComponentModel.DataAnnotations;
using FinTrack.Web.Models.Entities;

namespace FinTrack.Web.Models.ViewModels;

public class AccountFormViewModel
{
    public long Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(50, ErrorMessage = "Name cannot exceed 50 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string AccountType { get; set; } = "BANK";

    [Range(-9999999999999.99, 9999999999999.99, ErrorMessage = "Invalid balance amount.")]
    public decimal Balance { get; set; }

    public bool IsIncludedInNetWorth { get; set; } = true;
}