namespace CondoPackages.Web.Models.KeyLoans;

public sealed record KeyLoanSummary(
    int Id,
    KeyArea Area,
    string Apartment,
    string ResidentName,
    KeyLoanStatus Status,
    DateTime PickedUpAtUtc);
