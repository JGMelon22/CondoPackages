using CondoPackages.Web.Models.Domain.Deliveries;

namespace CondoPackages.Web.Models.ViewModels.Deliveries;

public class DeliveryListFilter
{
    public string? Search { get; set; }
    public DeliveryStatus? Status { get; set; }
    public DateOnly? From { get; set; }
    public DateOnly? To { get; set; }
    public int Page { get; set; }
    public bool HasInvalidPeriod()
        => From > To;

}
