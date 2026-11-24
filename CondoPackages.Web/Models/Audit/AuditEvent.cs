using System.Globalization;
using System.Text.Json;
using CondoPackages.Web.Models.Deliveries;

namespace CondoPackages.Web.Models.Audit;

public class AuditEvent
{
    private const string DeliveryEntityType = "Delivery";

    public long Id { get; set; }
    public DateTime OccurredAtUtc { get; set; }
    public string? UserId { get; set; }
    public AuditAction Action { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string? Reason { get; set; }

    public static AuditEvent ForDeliveryCreated(Delivery delivery, string userId, DateTime nowUtc)
    {
        return new AuditEvent()
        {
            OccurredAtUtc = nowUtc,
            UserId = userId,
            Action = AuditAction.DeliveryCreated,
            EntityType = DeliveryEntityType,
            EntityId = delivery.Id.ToString(CultureInfo.InvariantCulture),
            NewValues = JsonSerializer.Serialize(new
            {
                apartment = delivery.Apartment,
                status = delivery.Status.ToString()
            })
        };
    }
}