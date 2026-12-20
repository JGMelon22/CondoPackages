using System.ComponentModel.DataAnnotations;
using CondoPackages.Web.Models.Domain.Common;

namespace CondoPackages.Web.Models.ViewModels.Deliveries;

public record CreateDeliveryViewModel(
    [property: Display(Name = "Apartamento")]
    [param: Required(ErrorMessage = "Informe o apartamento.")]
    [param: ValidApartment]
    string Apartment = "",
    [property: Display(Name = "Nome do destinatário")]
    [param: Required(ErrorMessage = "Informe o nome do destinatário.")]
    [param: StringLength(200, ErrorMessage = "O nome do destinatário deve ter no máximo {1} caracteres.")]
    string RecipientName = "",
    [property: Display(Name = "Transportadora")]
    [param: StringLength(100, ErrorMessage = "A transportadora deve ter no máximo {1} caracteres.")]
    string? Carrier = null,
    [property: Display(Name = "Código de rastreio")]
    [param: StringLength(50, ErrorMessage = "O código de rastreio deve ter no máximo {1} caracteres.")]
    string? TrackingCode = null,
    [property: Display(Name = "Descrição")]
    [param: StringLength(200, ErrorMessage = "A descrição deve ter no máximo {1} caracteres.")]
    string? Description = null
);