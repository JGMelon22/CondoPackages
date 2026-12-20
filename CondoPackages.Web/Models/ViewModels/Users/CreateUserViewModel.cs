using System.ComponentModel.DataAnnotations;

namespace CondoPackages.Web.Models.ViewModels.Users;

public record CreateUserViewModel(
    [property: Display(Name = "Nome de usuário")]
    [param: Required(ErrorMessage = "Informe o nome de usuário.")]
    [param: RegularExpression(@"^\S{3,50}$",
        ErrorMessage = "O nome de usuário deve ter de 3 a 50 caracteres, sem espaços.")]
    string UserName = "",
    [property: Display(Name = "Papel")]
    [param: Required(ErrorMessage = "Escolha o papel.")]
    string Role = ""
);