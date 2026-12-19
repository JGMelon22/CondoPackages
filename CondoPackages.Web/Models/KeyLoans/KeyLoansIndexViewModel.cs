using CondoPackages.Web.Models.Paging;

namespace CondoPackages.Web.Models.KeyLoans;

public sealed record KeyLoansIndexViewModel(
    IReadOnlyList<KeyLoanListItem> Active,
    PagedResponseOffSet<KeyLoanListItem> History);
