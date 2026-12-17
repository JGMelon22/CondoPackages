using System.ComponentModel.DataAnnotations;

namespace CondoPackages.Web.Models.Deliveries;

public class DeliveryReportViewModel
{
    public DeliveryStatus? Status { get; set; }

    [Required(ErrorMessage = "Informe a data inicial.")]
    public DateOnly? From { get; set; }

    [Required(ErrorMessage = "Informe a data final.")]
    public DateOnly? To { get; set; }
}
