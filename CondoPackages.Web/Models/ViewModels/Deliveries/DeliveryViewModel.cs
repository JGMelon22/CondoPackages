using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace CondoPackages.Web.Models.ViewModels.Deliveries;

public record DeliveryViewModel(
    [property: Display(Name = "Nome de quem retirou")]
    [param: Required(ErrorMessage = "Informe o nome de quem retirou a encomenda.")]
    [param: StringLength(200, ErrorMessage = "O nome de quem retirou deve ter no máximo {1} caracteres.")]
    string CollectedByName = "",

    [property: Display(Name = "Assinatura do condômino / responsável pela retirada")]
    [param: Required(ErrorMessage = "Anexe a foto da assinatura de quem retirou a encomenda.")]
    IFormFile? Signature = null
);
