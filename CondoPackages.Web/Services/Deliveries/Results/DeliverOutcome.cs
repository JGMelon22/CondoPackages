namespace CondoPackages.Web.Services.Deliveries.Results;

public union DeliverOutcome(DeliveryDelivered, DeliveryNotFound, DeliveryConflict, DeliveryInvalidSignature);
