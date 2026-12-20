using CondoPackages.Web.Models.Domain.Deliveries;

namespace CondoPackages.Web.Models.ViewModels.Deliveries;

public record DeliveryListItem
{
    public int Id { get; init; }
    public string Apartment { get; init; } = string.Empty;
    public string RecipientName { get; init; } = string.Empty;
    public string? Carrier { get; init; }
    public string? TrackingCode { get; init; }
    public DeliveryStatus Status { get; init; }
    public string? CollectedByName { get; init; }
    public string? CancellationReason { get; init; }
    public DateTime ReceivedAtUtc { get; init; }
}