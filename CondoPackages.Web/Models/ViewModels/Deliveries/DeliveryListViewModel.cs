using CondoPackages.Web.Models.Domain.Common;

namespace CondoPackages.Web.Models.ViewModels.Deliveries;

public record DeliveryListViewModel
{
    public required DeliveryListFilter Filter { get; init; }
    public required PagedResponseOffSet<DeliveryListItem> Result { get; init; }
}