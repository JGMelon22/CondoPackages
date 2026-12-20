using CondoPackages.Web.Models.Domain.Audit;

namespace CondoPackages.Web.Models.ViewModels.Audit;

public record AuditListItem
{
    public long Id { get; init; }
    public DateTime OccurredAtUtc { get; init; }
    public string? UserName { get; init; }
    public AuditAction Action { get; init; }
    public string EntityType { get; init; } = string.Empty;
    public string EntityId { get; init; } = string.Empty;
    public string? OldValues { get; init; }
    public string? NewValues { get; init; }
    public string? Reason { get; init; }
}