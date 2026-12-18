using CondoPackages.Web.Models.KeyLoans;
using CondoPackages.Web.Services.KeyLoans.Results;

namespace CondoPackages.Web.Services.KeyLoans;

public interface IKeyLoanService
{
    Task<PickUpKeyOutcome> PickUpAsync(
        string actorUserId, KeyArea area, string apartment, string residentName,
        CancellationToken cancellationToken = default);

    Task<ReturnKeyOutcome> ReturnAsync(
        string actorUserId, int id, CancellationToken cancellationToken = default);

    Task<CancelKeyOutcome> CancelAsync(
        string actorUserId, int id, string reason, CancellationToken cancellationToken = default);
}
