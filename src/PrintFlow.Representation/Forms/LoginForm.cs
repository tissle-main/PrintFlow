using System.ComponentModel.DataAnnotations;

namespace PrintFlow.Representation.Forms;

internal sealed class LoginForm
{
    [Required(ErrorMessage = "Вкажіть email.")]
    [EmailAddress(ErrorMessage = "Некоректний email.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Вкажіть пароль.")]
    public string Password { get; set; } = "";
}