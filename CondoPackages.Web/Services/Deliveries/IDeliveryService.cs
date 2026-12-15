using CondoPackages.Web.Models.Deliveries;

namespace CondoPackages.Web.Services.Deliveries;

public interface IDeliveryService
{
    Task CreateAsync(
        string actorUserId, CreateDeliveryViewModel model, CancellationToken cancellationToken = default);
}
