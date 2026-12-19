namespace CondoPackages.Web.Models.KeyLoans;

public sealed record KeyLoanReportRow(
    KeyArea Area,
    string Apartment,
    KeyLoanStatus Status,
    DateTime PickedUpAtUtc,
    DateTime? ReturnedAtUtc,
    DateTime? CancelledAtUtc);
