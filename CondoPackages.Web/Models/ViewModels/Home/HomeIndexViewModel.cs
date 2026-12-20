using CondoPackages.Web.Models.Domain.Deliveries;
using CondoPackages.Web.Models.ViewModels.Deliveries;
using CondoPackages.Web.Models.Domain.Common;

namespace CondoPackages.Web.Models.ViewModels.Home;

public record HomeIndexViewModel(int PendingCount, IReadOnlyList<DeliveryListItem> RecentPending);
