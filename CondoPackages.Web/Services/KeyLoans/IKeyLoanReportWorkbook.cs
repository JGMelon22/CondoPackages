using CondoPackages.Web.Models.ViewModels.KeyLoans;

namespace CondoPackages.Web.Services.KeyLoans;

public interface IKeyLoanReportWorkbook
{
    byte[] Build(IReadOnlyList<KeyLoanReportRow> rows);
}
