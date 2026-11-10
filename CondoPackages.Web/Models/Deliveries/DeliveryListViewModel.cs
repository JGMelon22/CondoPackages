using CondoPackages.Web.Models.Paging;

namespace CondoPackages.Web.Models.Deliveries;

public record DeliveryListViewModel
{
    public required DeliveryListFilter Filter { get; init; }
    public required PagedResponseOffSet<DeliveryListItem> Result { get; init; }
}