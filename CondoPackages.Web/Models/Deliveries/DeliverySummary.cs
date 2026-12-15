namespace CondoPackages.Web.Models.Deliveries;

public sealed record DeliverySummary(int Id, string Apartment, string RecipientName, DeliveryStatus Status);
