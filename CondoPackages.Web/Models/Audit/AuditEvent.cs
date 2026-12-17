using System.Globalization;
using System.Text.Json;
using CondoPackages.Web.Models.Deliveries;

namespace CondoPackages.Web.Models.Audit;

public class AuditEvent
{
    public long Id { get; set; }
    public DateTime OccurredAtUtc { get; set; }
    public string? UserId { get; set; }
    public AuditAction Action { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string? Reason { get; set; }

    private const string DeliveryReportEntityId = "xlsx";

    public static AuditEvent ForDeliveryCreated(Delivery delivery, string userId, DateTime nowUtc)
    {
        RequiredId(delivery);

        return new AuditEvent
        {
            OccurredAtUtc = nowUtc,
            UserId = userId,
            Action = AuditAction.DeliveryCreated,
            EntityType = AuditEntityTypes.Delivery,
            EntityId = delivery.Id.ToString(CultureInfo.InvariantCulture),
            NewValues = JsonSerializer.Serialize(new
            {
                apartment = delivery.Apartment,
                status = delivery.Status.ToString()
            })
        };
    }

    public static AuditEvent ForDeliveryDelivered(Delivery delivery, string userId, DateTime nowUtc)
    {
        return ForStatusChange(delivery, userId, nowUtc, AuditAction.DeliveryDelivered, DeliveryStatus.Pending,
                               DeliveryStatus.Delivered, null);
    }

    public static AuditEvent ForDeliveryCancelled(Delivery delivery, string userId, DateTime nowUtc, string reason)
    {
        return ForStatusChange(delivery, userId, nowUtc, AuditAction.DeliveryCancelled, DeliveryStatus.Pending,
                               DeliveryStatus.Cancelled, reason);
    }

    public static AuditEvent ForUserCreated(string userId, string targetUserId, DateTime nowUtc, string role)
    {
        return ForUser(userId, targetUserId, nowUtc, AuditAction.UserCreated,
                       null,
                       JsonSerializer.Serialize(new { role, active = true }));
    }

    public static AuditEvent ForUserDeactivated(string userId, string targetUserId, DateTime nowUtc)
    {
        return ForUser(userId, targetUserId, nowUtc, AuditAction.UserDeactivated,
                       JsonSerializer.Serialize(new { active = true }),
                       JsonSerializer.Serialize(new { active = false }));
    }

    public static AuditEvent ForUserReactivated(string userId, string targetUserId, DateTime nowUtc)
    {
        return ForUser(userId, targetUserId, nowUtc, AuditAction.UserReactivated,
                       JsonSerializer.Serialize(new { active = false }),
                       JsonSerializer.Serialize(new { active = true }));
    }

    public static AuditEvent ForUserRoleChanged(string userId, string targetUserId, DateTime nowUtc,
                                                string oldRole, string newRole)
    {
        return ForUser(userId, targetUserId, nowUtc, AuditAction.UserRoleChanged,
                       JsonSerializer.Serialize(new { role = oldRole }),
                       JsonSerializer.Serialize(new { role = newRole }));
    }

    public static AuditEvent ForUserPasswordReset(string userId, string targetUserId, DateTime nowUtc)
    {
        return ForUser(userId, targetUserId, nowUtc, AuditAction.UserPasswordReset, null, null);
    }

    public static AuditEvent ForDeliveryReportExported(string userId, DateTime nowUtc,
                                                       DeliveryStatus? status, DateOnly periodFrom, DateOnly periodTo, int rowCount)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentOutOfRangeException.ThrowIfNegative(rowCount);

        return new AuditEvent
        {
            OccurredAtUtc = nowUtc,
            UserId = userId,
            Action = AuditAction.DeliveryReportExported,
            EntityType = AuditEntityTypes.DeliveryReport,
            EntityId = DeliveryReportEntityId,
            NewValues = JsonSerializer.Serialize(new
            {
                status = status?.ToString(),
                periodFrom = periodFrom.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                periodTo = periodTo.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                rows = rowCount
            })
        };
    }

    private static AuditEvent ForStatusChange(Delivery delivery, string userId, DateTime nowUtc,
                                              AuditAction action, DeliveryStatus from, DeliveryStatus to, string? reason)
    {
        RequiredId(delivery);

        return new AuditEvent
        {
            OccurredAtUtc = nowUtc,
            UserId = userId,
            Action = action,
            EntityType = AuditEntityTypes.Delivery,
            EntityId = delivery.Id.ToString(CultureInfo.InvariantCulture),
            OldValues = JsonSerializer.Serialize(new { status = from.ToString() }),
            NewValues = JsonSerializer.Serialize(new { status = to.ToString() }),
            Reason = reason
        };
    }

    private static AuditEvent ForUser(string userId, string targetUserId, DateTime nowUtc,
                                      AuditAction action, string? oldValues, string? newValues)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(targetUserId);

        return new AuditEvent
        {
            OccurredAtUtc = nowUtc,
            UserId = userId,
            Action = action,
            EntityType = AuditEntityTypes.User,
            EntityId = targetUserId,
            OldValues = oldValues,
            NewValues = newValues
        };
    }

    private static void RequiredId(Delivery delivery)
    {
        if (delivery.Id <= 0)
            throw new InvalidOperationException(
            "A encomenda precisa ter Id (grave-a antes de montar o evento de auditoria).");
    }
}
