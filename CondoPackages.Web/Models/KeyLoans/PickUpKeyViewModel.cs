using System.ComponentModel.DataAnnotations;
using CondoPackages.Web.Models.Deliveries;

namespace CondoPackages.Web.Models.KeyLoans;

public record PickUpKeyViewModel(
    [property: Display(Name = "Apartamento")]
    [param: Required(ErrorMessage = "Informe o apartamento.")]
    [param: ValidApartment]
    string Apartment = "",
    [property: Display(Name = "Nome do morador")]
    [param: Required(ErrorMessage = "Informe o nome do morador.")]
    [param: StringLength(200, ErrorMessage = "O nome do morador deve ter no máximo {1} caracteres.")]
    string ResidentName = ""
);
