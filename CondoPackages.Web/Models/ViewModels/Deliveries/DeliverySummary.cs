using CondoPackages.Web.Models.Domain.Deliveries;

namespace CondoPackages.Web.Models.ViewModels.Deliveries;

public sealed record DeliverySummary(int Id, string Apartment, string RecipientName, DeliveryStatus Status);
