using CondoPackages.Web.Models.Domain.KeyLoans;

namespace CondoPackages.Web.Models.ViewModels.KeyLoans;

public sealed record KeyLoanReportRow(
    KeyArea Area,
    string Apartment,
    KeyLoanStatus Status,
    DateTime PickedUpAtUtc,
    DateTime? ReturnedAtUtc,
    DateTime? CancelledAtUtc);
