using CondoPackages.Web.Models.ViewModels.Deliveries;

namespace CondoPackages.Web.Services.Deliveries;

public interface IDeliveryReportWorkbook
{
    byte[] Build(IReadOnlyList<DeliveryReportRow> rows);
}
