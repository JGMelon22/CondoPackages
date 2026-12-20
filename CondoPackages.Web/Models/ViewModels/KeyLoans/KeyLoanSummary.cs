using CondoPackages.Web.Models.Domain.KeyLoans;

namespace CondoPackages.Web.Models.ViewModels.KeyLoans;

public sealed record KeyLoanSummary(
    int Id,
    KeyArea Area,
    string Apartment,
    string ResidentName,
    KeyLoanStatus Status,
    DateTime PickedUpAtUtc);
