namespace CondoPackages.Web.Models.Domain.KeyLoans;

public static class KeyLoanStatusExtensions
{
    public static string ToLabel(this KeyLoanStatus status)
    {
        return status switch
        {
            KeyLoanStatus.PickedUp => "Em uso",
            KeyLoanStatus.Returned => "Devolvida",
            KeyLoanStatus.Cancelled => "Cancelada",
            _ => status.ToString()
        };
    }
}
