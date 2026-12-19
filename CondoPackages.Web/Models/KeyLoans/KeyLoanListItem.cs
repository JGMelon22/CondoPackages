namespace CondoPackages.Web.Models.KeyLoans;

public sealed record KeyLoanListItem(
    int Id,
    KeyArea Area,
    string Apartment,
    string ResidentName,
    KeyLoanStatus Status,
    DateTime PickedUpAtUtc,
    DateTime? ReturnedAtUtc,
    DateTime? CancelledAtUtc,
    string? CancellationReason);
