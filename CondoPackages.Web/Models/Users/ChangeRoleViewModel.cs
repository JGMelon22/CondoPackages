using System.ComponentModel.DataAnnotations;

namespace CondoPackages.Web.Models.Users;

public class ChangeRoleViewModel
{
    [Required(ErrorMessage = "Escolha um papel.")]
    [Display(Name = "Papel")]
    public string Role { get; set; } = string.Empty;
}