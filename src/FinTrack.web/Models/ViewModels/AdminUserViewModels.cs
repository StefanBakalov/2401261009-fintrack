using System.ComponentModel.DataAnnotations;

namespace FinTrack.Web.Models.ViewModels;

public class AdminUserIndexViewModel
{
    public List<FinTrack.Web.Models.Entities.User> Users { get; set; } = new();
    public string? SearchString { get; set; }
}

public class UserFormViewModel
{
    public long Id { get; set; }

    [Required, StringLength(60)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [Range(0, 2)]
    public int RoleLevel { get; set; }

    public bool IsActive { get; set; } = true;

    [DataType(DataType.Password)]
    public string? Password { get; set; }
}