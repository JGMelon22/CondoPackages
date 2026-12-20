using CondoPackages.Web.Models.Domain.Audit;
using CondoPackages.Web.Models.ViewModels.Audit;
using CondoPackages.Web.Models.Domain.Deliveries;
using CondoPackages.Web.Models.ViewModels.Deliveries;
using CondoPackages.Web.Models.Domain.Common;

namespace CondoPackages.Tests.Deliveries;

public class DeliveryTransitionsTests
{
    private static readonly DateTime NowUtc = new(2026, 11, 20, 12, 0, 0, 0, DateTimeKind.Utc);

    [Test]
    public void Should_MarkAsDelivered_When_Pending()
    {
        // Arrange
        Delivery delivery = new() { Status = DeliveryStatus.Pending };

        // Act
        var result = delivery.TryMarkAsDelivered("Maria", "user-1", NowUtc);

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result, Is.True);
            Assert.That(delivery.Status, Is.EqualTo(DeliveryStatus.Delivered));
            Assert.That(delivery.DeliveredAtUtc, Is.EqualTo(NowUtc));
            Assert.That(delivery.DeliveredByUserId, Is.EqualTo("user-1"));
            Assert.That(delivery.CollectedByName, Is.EqualTo("Maria"));
            Assert.That(delivery.CancelledAtUtc, Is.Null);
            Assert.That(delivery.CancelledByUserId, Is.Null);
            Assert.That(delivery.CancellationReason, Is.Null);
        });
    }

    [TestCase(DeliveryStatus.Delivered)]
    [TestCase(DeliveryStatus.Cancelled)]
    public void Should_RefuseDelivery_When_NotPending(DeliveryStatus status)
    {
        // Arrange
        Delivery delivery = new() { Status = status };

        // Act
        var result = delivery.TryMarkAsDelivered("Maria", "user-1", NowUtc);

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result, Is.False);
            Assert.That(delivery.Status, Is.EqualTo(status));
            Assert.That(delivery.DeliveredAtUtc, Is.Null);
            Assert.That(delivery.DeliveredByUserId, Is.Null);
            Assert.That(delivery.CollectedByName, Is.Null);
        });
    }

    [Test]
    public void Should_Cancel_When_Pending()
    {
        // Arrange
        Delivery delivery = new() { Status = DeliveryStatus.Pending };

        // Act
        var result = delivery.TryCancel("Entrega na torre errada", "user-1", NowUtc);

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result, Is.True);
            Assert.That(delivery.Status, Is.EqualTo(DeliveryStatus.Cancelled));
            Assert.That(delivery.CancelledAtUtc, Is.EqualTo(NowUtc));
            Assert.That(delivery.CancelledByUserId, Is.EqualTo("user-1"));
            Assert.That(delivery.CancellationReason, Is.EqualTo("Entrega na torre errada"));
            Assert.That(delivery.DeliveredAtUtc, Is.Null);
            Assert.That(delivery.DeliveredByUserId, Is.Null);
            Assert.That(delivery.CollectedByName, Is.Null);
        });
    }

    [TestCase(DeliveryStatus.Delivered)]
    [TestCase(DeliveryStatus.Cancelled)]
    public void Should_RefuseCancellation_When_NotPending(DeliveryStatus status)
    {
        // Arrange
        Delivery delivery = new() { Status = status };

        // Act
        var result = delivery.TryCancel("Entrega na torre errada", "user-1", NowUtc);

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(result, Is.False);
            Assert.That(delivery.Status, Is.EqualTo(status));
            Assert.That(delivery.CancelledAtUtc, Is.Null);
            Assert.That(delivery.CancelledByUserId, Is.Null);
            Assert.That(delivery.CancellationReason, Is.Null);
        });
    }

    [Test]
    public void Should_Throw_When_DeliveryHasNoId()
    {
        // Arrange
        Delivery delivery = new() { Apartment = "1203" };

        // Act + Assert
        Assert.Throws<InvalidOperationException>(() => { AuditEvent.ForDeliveryCreated(delivery, "user-1", NowUtc); });
    }
}
