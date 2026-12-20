using CondoPackages.Web.Models.Domain.Common;

namespace CondoPackages.Web.Models.ViewModels.KeyLoans;

public sealed record KeyLoansIndexViewModel(
    IReadOnlyList<KeyLoanListItem> Active,
    PagedResponseOffSet<KeyLoanListItem> History);
