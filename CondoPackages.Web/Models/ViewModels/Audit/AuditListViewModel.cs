using CondoPackages.Web.Models.Domain.Common;

namespace CondoPackages.Web.Models.ViewModels.Audit;

public record AuditListViewModel
{
    public required AuditListFilter Filter { get; init; }
    public required PagedResponseOffSet<AuditListItem> Result { get; init; }
}