using System.ComponentModel.DataAnnotations;

namespace FaultBlogSystem.ViewModels;

public class RegisterViewModel
{
    [Required, StringLength(50, MinimumLength = 3), Display(Name = "Kullanıcı adı")]
    public string UserName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150), Display(Name = "E-posta")]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 8), Display(Name = "Şifre")]
    [RegularExpression(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d).+$", ErrorMessage = "Şifre büyük harf, küçük harf ve rakam içermelidir.")]
    public string Password { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), Compare(nameof(Password)), Display(Name = "Şifre tekrar")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class LoginViewModel
{
    [Required, Display(Name = "E-posta veya kullanıcı adı")]
    public string Login { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), Display(Name = "Şifre")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Beni hatirla")]
    public bool RememberMe { get; set; }
}
