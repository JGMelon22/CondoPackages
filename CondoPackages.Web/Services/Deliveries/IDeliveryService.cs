using CondoPackages.Web.Models.Deliveries;
using CondoPackages.Web.Models.Paging;
using CondoPackages.Web.Services.Deliveries.Results;

namespace CondoPackages.Web.Services.Deliveries;

public interface IDeliveryService
{
    Task<DeliverySummary?> GetSummaryAsync(int id, CancellationToken cancellationToken = default);

    Task<DeliveryDetails?> GetDetailsAsync(int id, CancellationToken cancellationToken = default);

    Task<SignatureImage?> GetSignatureAsync(int id, CancellationToken cancellationToken = default);

    Task<PagedResponseOffSet<DeliveryListItem>> ListAsync(
        DeliveryListFilter filter, CancellationToken cancellationToken = default);

    Task<List<DeliveryReportRow>> ListForReportAsync(
        DeliveryStatus? status, DateOnly periodFrom, DateOnly periodTo, CancellationToken cancellationToken = default);

    Task<int> CountPendingAsync(CancellationToken cancellationToken = default);

    Task<List<DeliveryListItem>> ListRecentPendingAsync(int take, CancellationToken cancellationToken = default);

    Task CreateAsync(string actorUserId, CreateDeliveryViewModel model, CancellationToken cancellationToken = default);

    Task<CancelOutcome> CancelAsync(string actorUserId, int id, string reason, CancellationToken cancellationToken = default);

    Task<DeliverOutcome> DeliverAsync(
        string actorUserId, int id, string collectedByName, Stream signature, CancellationToken cancellationToken = default);

    Task<DeliveryReportFile> ExportReportAsync(
        string actorUserId, DeliveryStatus? status, DateOnly periodFrom, DateOnly periodTo,
        CancellationToken cancellationToken = default);
}
