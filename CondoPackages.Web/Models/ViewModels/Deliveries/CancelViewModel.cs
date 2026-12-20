using System.ComponentModel.DataAnnotations;

namespace CondoPackages.Web.Models.ViewModels.Deliveries;

public record CancelViewModel(
    [property: Display(Name = "Justificativa do cancelamento")]
    [param: Required(ErrorMessage = "Informe a justificativa do cancelamento.")]
    [param: StringLength(500, ErrorMessage = "A justificativa deve ter no máximo {1} caracteres.")]
    string CancellationReason = ""
);