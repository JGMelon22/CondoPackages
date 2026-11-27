namespace CondoPackages.Web.Models.Audit;

public static class AuditActionExtensions
{
    public static string ToLabel(this AuditAction action)
        => action switch
        {
            AuditAction.DeliveryCreated => "Encomenda registrada",
            AuditAction.DeliveryDelivered => "Entregada registrada",
            AuditAction.DeliveryCancelled => "Encomenda cancelada",
            _ => action.ToString()
        };
}