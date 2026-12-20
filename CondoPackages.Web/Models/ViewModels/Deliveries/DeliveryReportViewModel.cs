using System.ComponentModel.DataAnnotations;
using CondoPackages.Web.Models.Domain.Deliveries;

namespace CondoPackages.Web.Models.ViewModels.Deliveries;

public class DeliveryReportViewModel
{
    public DeliveryStatus? Status { get; set; }

    [Required(ErrorMessage = "Informe a data inicial.")]
    public DateOnly? From { get; set; }

    [Required(ErrorMessage = "Informe a data final.")]
    public DateOnly? To { get; set; }
}
