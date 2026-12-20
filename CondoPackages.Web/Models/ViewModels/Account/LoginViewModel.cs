using System.ComponentModel.DataAnnotations;

namespace CondoPackages.Web.Models.ViewModels.Account;

public class LoginViewModel
{
    [Required(ErrorMessage = "Informe o nome de usuário.")]
    [StringLength(256)]
    [Display(Name = "Nome de usuário")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a senha.")]
    [DataType(DataType.Password)]
    [Display(Name = "Senha")]
    public string Password { get; set; } = string.Empty;
}
