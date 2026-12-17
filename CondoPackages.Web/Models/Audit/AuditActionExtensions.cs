namespace CondoPackages.Web.Models.Audit;

public static class AuditActionExtensions
{
    public static string ToLabel(this AuditAction action)
    {
        return action switch
        {
                AuditAction.DeliveryCreated => "Encomenda registrada",
                AuditAction.DeliveryDelivered => "Encomenda entregue",
                AuditAction.DeliveryCancelled => "Encomenda cancelada",
                AuditAction.UserCreated => "Usuário criado",
                AuditAction.UserDeactivated => "Usuário desativado",
                AuditAction.UserReactivated => "Usuário reativado",
                AuditAction.UserRoleChanged => "Papel alterado",
                AuditAction.UserPasswordReset => "Senha redefinida",
                AuditAction.DeliveryReportExported => "Relatório de encomendas exportado",
                _ => action.ToString()
                };
    }
}
