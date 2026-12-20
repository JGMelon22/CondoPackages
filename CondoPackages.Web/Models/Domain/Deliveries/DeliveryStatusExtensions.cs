namespace CondoPackages.Web.Models.Domain.Deliveries;

public static class DeliveryStatusExtensions
{
    public static string ToLabel(this DeliveryStatus status)
    {
        return status switch
        {
            DeliveryStatus.Pending => "Pendente",
            DeliveryStatus.Delivered => "Entregue",
            DeliveryStatus.Cancelled => "Cancelada",
            _ => throw new ArgumentOutOfRangeException(nameof(status))
        };
    }
}