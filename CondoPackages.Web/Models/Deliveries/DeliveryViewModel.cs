using System.ComponentModel.DataAnnotations;

namespace CondoPackages.Web.Models.Deliveries;

public record DeliveryViewModel(
    [property: Display(Name = "Nome de quem retirou")]
    [param: Required(ErrorMessage = "Informe o nome de quem retirou a encomenda.")]
    [param: StringLength(200, ErrorMessage = "O nome de quem retirou deve ter no máximo {1} caracteres.")]
    string CollectedByName = ""
);