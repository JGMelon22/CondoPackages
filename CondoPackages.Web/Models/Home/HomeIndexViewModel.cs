using CondoPackages.Web.Models.Deliveries;

namespace CondoPackages.Web.Models.Home;

public record HomeIndexViewModel(int PendingCount, IReadOnlyList<DeliveryListItem> RecentPending);
