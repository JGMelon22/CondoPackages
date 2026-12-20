namespace CondoPackages.Web.Models.ViewModels.Deliveries;

public record DeliveryReportFile(byte[] Content, string FileName)
{
    public const string ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
}
