using CondoPackages.Web.Models.Domain.Deliveries;

namespace CondoPackages.Web.Models.ViewModels.Deliveries;

public class DeliveryReportRow
{
    public string Apartment { get; init; } = string.Empty;
    public string RecipientName { get; init; } = string.Empty;
    public string? Carrier { get; init; }
    public string? TrackingCode { get; init; }
    public DeliveryStatus Status { get; init; }
    public DateTime ReceivedAtUtc { get; init; }
    public DateTime? DeliveredAtUtc { get; init; }
    public string? CollectedByName { get; init; }
    public DateTime? CancelledAtUtc { get; init; }
}
