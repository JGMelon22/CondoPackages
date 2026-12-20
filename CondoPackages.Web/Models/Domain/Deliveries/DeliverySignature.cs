namespace CondoPackages.Web.Models.Domain.Deliveries;

public class DeliverySignature
{
    public int DeliveryId { get; set; }
    public byte[] Content { get; set; } = [];
    public string ContentType { get; set; } = string.Empty;
}
