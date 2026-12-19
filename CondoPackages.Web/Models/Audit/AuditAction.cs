namespace CondoPackages.Web.Models.Audit;

public enum AuditAction
{
    DeliveryCreated,
    DeliveryDelivered,
    DeliveryCancelled,
    UserCreated,
    UserDeactivated,
    UserReactivated,
    UserRoleChanged,
    UserPasswordReset,
    DeliveryReportExported,
    KeyLoanPickedUp,
    KeyLoanReturned,
    KeyLoanCancelled,
    KeyLoanReportExported
}
