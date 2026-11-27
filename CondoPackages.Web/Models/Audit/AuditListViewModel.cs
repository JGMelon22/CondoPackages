using CondoPackages.Web.Models.Paging;

namespace CondoPackages.Web.Models.Audit;

public record AuditListViewModel
{
    public required AuditListFilter Filter { get; init; }
    public required PagedResponseOffSet<AuditListItem> Result { get; init; }
};