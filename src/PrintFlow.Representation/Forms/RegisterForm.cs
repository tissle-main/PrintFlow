using System.ComponentModel.DataAnnotations;

namespace PrintFlow.Representation.Forms;

internal sealed class RegisterForm
{
    [Required(ErrorMessage = "Вкажіть email.")]
    [EmailAddress(ErrorMessage = "Некоректний email.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Вкажіть пароль.")]
    [MinLength(8, ErrorMessage = "Пароль має містити щонайменше 8 символів.")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Повторіть пароль.")]
    [Compare(nameof(Password), ErrorMessage = "Паролі не збігаються.")]
    public string ConfirmPassword { get; set; } = "";
}