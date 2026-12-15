using CondoPackages.Web.Models.Deliveries;
using CondoPackages.Web.Services.Deliveries.Results;

namespace CondoPackages.Web.Services.Deliveries;

public interface IDeliveryService
{
    Task<DeliverySummary?> GetSummaryAsync(int id, CancellationToken cancellationToken = default);

    Task CreateAsync(
        string actorUserId, CreateDeliveryViewModel model, CancellationToken cancellationToken = default);

    Task<DeliverOutcome> DeliverAsync(
        string actorUserId, int id, string collectedByName, CancellationToken cancellationToken = default);

    Task<CancelOutcome> CancelAsync(
        string actorUserId, int id, string reason, CancellationToken cancellationToken = default);
}
