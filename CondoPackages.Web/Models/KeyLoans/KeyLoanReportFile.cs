namespace CondoPackages.Web.Models.KeyLoans;

public sealed record KeyLoanReportFile(byte[] Content, string FileName)
{
    public const string ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
}
