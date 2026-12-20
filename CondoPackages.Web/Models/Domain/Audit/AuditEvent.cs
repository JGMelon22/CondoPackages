using System.Globalization;
using System.Text.Json;
using CondoPackages.Web.Models.Domain.Deliveries;
using CondoPackages.Web.Models.ViewModels.Deliveries;
using CondoPackages.Web.Models.Domain.Common;
using CondoPackages.Web.Models.Domain.KeyLoans;
using CondoPackages.Web.Models.ViewModels.KeyLoans;

namespace CondoPackages.Web.Models.Domain.Audit;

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
    private const string KeyLoanReportEntityId = "xlsx";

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

    public static AuditEvent ForKeyLoanPickedUp(KeyLoan loan, string userId, DateTime nowUtc)
    {
        RequiredId(loan);

        // Sem o nome do morador: só área, apartamento e status (D-037).
        return new AuditEvent
        {
            OccurredAtUtc = nowUtc,
            UserId = userId,
            Action = AuditAction.KeyLoanPickedUp,
            EntityType = AuditEntityTypes.KeyLoan,
            EntityId = loan.Id.ToString(CultureInfo.InvariantCulture),
            NewValues = JsonSerializer.Serialize(new
            {
                area = loan.Area.ToString(),
                apartment = loan.Apartment,
                status = loan.Status.ToString()
            })
        };
    }

    public static AuditEvent ForKeyLoanReturned(KeyLoan loan, string userId, DateTime nowUtc)
    {
        return ForKeyLoanStatusChange(loan, userId, nowUtc, AuditAction.KeyLoanReturned,
                                      KeyLoanStatus.Returned, null);
    }

    public static AuditEvent ForKeyLoanCancelled(KeyLoan loan, string userId, DateTime nowUtc, string reason)
    {
        return ForKeyLoanStatusChange(loan, userId, nowUtc, AuditAction.KeyLoanCancelled,
                                      KeyLoanStatus.Cancelled, reason);
    }

    public static AuditEvent ForKeyLoanReportExported(string userId, DateTime nowUtc,
                                                      KeyArea? area, KeyLoanStatus? status,
                                                      DateOnly periodFrom, DateOnly periodTo, int rowCount)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentOutOfRangeException.ThrowIfNegative(rowCount);

        return new AuditEvent
        {
            OccurredAtUtc = nowUtc,
            UserId = userId,
            Action = AuditAction.KeyLoanReportExported,
            EntityType = AuditEntityTypes.KeyLoanReport,
            EntityId = KeyLoanReportEntityId,
            NewValues = JsonSerializer.Serialize(new
            {
                area = area?.ToString(),
                status = status?.ToString(),
                periodFrom = periodFrom.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                periodTo = periodTo.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                rows = rowCount
            })
        };
    }

    private static AuditEvent ForKeyLoanStatusChange(KeyLoan loan, string userId, DateTime nowUtc,
                                                     AuditAction action, KeyLoanStatus to, string? reason)
    {
        RequiredId(loan);

        return new AuditEvent
        {
            OccurredAtUtc = nowUtc,
            UserId = userId,
            Action = action,
            EntityType = AuditEntityTypes.KeyLoan,
            EntityId = loan.Id.ToString(CultureInfo.InvariantCulture),
            OldValues = JsonSerializer.Serialize(new { status = KeyLoanStatus.PickedUp.ToString() }),
            NewValues = JsonSerializer.Serialize(new { status = to.ToString() }),
            Reason = reason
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

    private static void RequiredId(KeyLoan loan)
    {
        if (loan.Id <= 0)
            throw new InvalidOperationException(
            "O empréstimo de chave precisa ter Id (grave-o antes de montar o evento de auditoria).");
    }
}
