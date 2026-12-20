using CondoPackages.Web.Models.Domain.KeyLoans;
using CondoPackages.Web.Models.ViewModels.KeyLoans;
using CondoPackages.Web.Models.Domain.Common;
using CondoPackages.Web.Services.KeyLoans.Results;

namespace CondoPackages.Web.Services.KeyLoans;

public interface IKeyLoanService
{
    Task<KeyLoanSummary?> GetSummaryAsync(int id, CancellationToken cancellationToken = default);

    // Empréstimos em uso agora (no máximo um por área).
    Task<List<KeyLoanListItem>> ListActiveAsync(CancellationToken cancellationToken = default);

    Task<PagedResponseOffSet<KeyLoanListItem>> ListHistoryAsync(
        int page, CancellationToken cancellationToken = default);

    Task<PickUpKeyOutcome> PickUpAsync(
        string actorUserId, KeyArea area, string apartment, string residentName,
        CancellationToken cancellationToken = default);

    Task<ReturnKeyOutcome> ReturnAsync(
        string actorUserId, int id, CancellationToken cancellationToken = default);

    Task<CancelKeyOutcome> CancelAsync(
        string actorUserId, int id, string reason, CancellationToken cancellationToken = default);

    Task<KeyLoanReportFile> ExportReportAsync(
        string actorUserId, KeyArea? area, KeyLoanStatus? status, DateOnly periodFrom, DateOnly periodTo,
        CancellationToken cancellationToken = default);
}
