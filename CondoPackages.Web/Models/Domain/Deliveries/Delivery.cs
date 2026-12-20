using System.ComponentModel.DataAnnotations;

namespace CondoPackages.Web.Models.Domain.Deliveries;

public class Delivery
{
    public int Id { get; set; }
    public string Apartment { get; set; } = string.Empty;
    public string RecipientName { get; set; } = string.Empty;
    public string? Carrier { get; set; }
    public string? TrackingCode { get; set; }
    public string? Description { get; set; }
    public DateTime ReceivedAtUtc { get; set; }
    public string ReceivedByUserId { get; set; } = string.Empty;
    public DeliveryStatus Status { get; set; } = DeliveryStatus.Pending;

    // Quando entregue
    public DateTime? DeliveredAtUtc { get; set; }
    public string? DeliveredByUserId { get; set; }
    public string? CollectedByName { get; set; }

    // Quando cancelado
    public DateTime? CancelledAtUtc { get; set; }
    public string? CancelledByUserId { get; set; }
    public string? CancellationReason { get; set; }

    [Timestamp] public uint Version { get; set; }

    public bool TryMarkAsDelivered(string collectedByName, string userId, DateTime nowUtc)
    {
        if (Status != DeliveryStatus.Pending)
            return false;

        Status = DeliveryStatus.Delivered;
        DeliveredAtUtc = nowUtc;
        DeliveredByUserId = userId;
        CollectedByName = collectedByName;
        return true;
    }

    public bool TryCancel(string reason, string userId, DateTime nowUtc)
    {
        if (Status != DeliveryStatus.Pending)
            return false;

        Status = DeliveryStatus.Cancelled;
        CancelledAtUtc = nowUtc;
        CancelledByUserId = userId;
        CancellationReason = reason;
        return true;
    }
}