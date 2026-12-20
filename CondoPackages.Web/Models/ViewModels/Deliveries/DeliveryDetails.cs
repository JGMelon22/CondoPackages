using CondoPackages.Web.Models.Domain.Deliveries;

namespace CondoPackages.Web.Models.ViewModels.Deliveries;

public sealed record DeliveryDetails
{
    public int Id { get; init; }
    public string Apartment { get; init; } = string.Empty;
    public string RecipientName { get; init; } = string.Empty;
    public string? Carrier { get; init; }
    public string? TrackingCode { get; init; }
    public string? Description { get; init; }
    public DeliveryStatus Status { get; init; }

    public DateTime ReceivedAtUtc { get; init; }
    public string? ReceivedByName { get; init; }

    public DateTime? DeliveredAtUtc { get; init; }
    public string? DeliveredByName { get; init; }
    public string? CollectedByName { get; init; }

    public bool HasSignature { get; init; }

    public DateTime? CancelledAtUtc { get; init; }
    public string? CancelledByName { get; init; }
    public string? CancellationReason { get; init; }
}
