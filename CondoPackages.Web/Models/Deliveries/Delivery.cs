namespace CondoPackages.Web.Models.Deliveries;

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
}