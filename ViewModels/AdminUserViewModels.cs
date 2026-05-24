using System.ComponentModel.DataAnnotations;
using FaultBlogSystem.Enums;

namespace FaultBlogSystem.ViewModels;

public class AdminUserEditViewModel
{
    public int Id { get; set; }

    [Required, StringLength(50, MinimumLength = 3), Display(Name = "Kullanıcı adı")]
    public string UserName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150), Display(Name = "E-posta")]
    public string Email { get; set; } = string.Empty;

    [Required, Display(Name = "Rol")]
    public UserRole Role { get; set; }

    public bool IsActive { get; set; }
}
