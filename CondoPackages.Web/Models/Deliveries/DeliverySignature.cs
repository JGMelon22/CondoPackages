namespace CondoPackages.Web.Models.Deliveries;

public class DeliverySignature
{
    public int DeliveryId { get; set; }
    public byte[] Content { get; set; } = [];
    public string ContentType { get; set; } = string.Empty;
}
