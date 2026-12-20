namespace CondoPackages.Web.Models.Domain.KeyLoans;

public static class KeyAreaExtensions
{
    public static string ToLabel(this KeyArea area)
    {
        return area switch
        {
            KeyArea.Barbecue => "Churrasqueira",
            KeyArea.PartyRoom => "Salão de festas",
            KeyArea.GymSauna => "Academia e sauna",
            _ => area.ToString()
        };
    }
}
