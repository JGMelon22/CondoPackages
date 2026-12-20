using CondoPackages.Web.Models.Domain.Audit;
using CondoPackages.Web.Models.ViewModels.Audit;
using CondoPackages.Web.Models.Domain.Deliveries;
using CondoPackages.Web.Models.ViewModels.Deliveries;
using CondoPackages.Web.Models.Domain.Common;

namespace CondoPackages.Tests.Audit;

public class AuditEventsTest
{
    private static readonly DateTime NowUtc = new(2026, 11, 24, 12, 0, 0, 0, DateTimeKind.Utc);

    [Test]
    public void Should_BuildCreateEvent_When_DeliveryRegistered()
    {
        // Arrange
        Delivery delivery = new() { Id = 42, Apartment = "1203", Status = DeliveryStatus.Pending };

        // Act
        var audit = AuditEvent.ForDeliveryCreated(delivery, "user-1", NowUtc);

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(audit.Action, Is.EqualTo(AuditAction.DeliveryCreated));
            Assert.That(audit.EntityType, Is.EqualTo("Delivery"));
            Assert.That(audit.EntityId, Is.EqualTo("42"));
            Assert.That(audit.UserId, Is.EqualTo("user-1"));
            Assert.That(audit.OccurredAtUtc, Is.EqualTo(NowUtc));
            Assert.That(audit.OldValues, Is.Null);
            Assert.That(audit.NewValues, Is.EqualTo("{\"apartment\":\"1203\",\"status\":\"Pending\"}"));
            Assert.That(audit.Reason, Is.Null);
        });
    }

    [Test]
    public void Should_BuildDeliveredEvent_When_DeliveryCompleted()
    {
        // Arrange
        Delivery delivery = new() { Id = 42, Apartment = "1203" };

        // Act
        var audit = AuditEvent.ForDeliveryDelivered(delivery, "user-1", NowUtc);

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(audit.Action, Is.EqualTo(AuditAction.DeliveryDelivered));
            Assert.That(audit.EntityType, Is.EqualTo("Delivery"));
            Assert.That(audit.EntityId, Is.EqualTo("42"));
            Assert.That(audit.UserId, Is.EqualTo("user-1"));
            Assert.That(audit.OccurredAtUtc, Is.EqualTo(NowUtc));
            Assert.That(audit.OldValues, Is.EqualTo("{\"status\":\"Pending\"}"));
            Assert.That(audit.NewValues, Is.EqualTo("{\"status\":\"Delivered\"}"));
            Assert.That(audit.Reason, Is.Null);
        });
    }

    [Test]
    public void Should_BuildCancelledEvent_When_DeliveryCancelled()
    {
        // Arrange
        Delivery delivery = new() { Id = 42, Apartment = "1203" };

        // Act
        var audit = AuditEvent.ForDeliveryCancelled(delivery, "user-1", NowUtc, "Entrega na torre errada");

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(audit.Action, Is.EqualTo(AuditAction.DeliveryCancelled));
            Assert.That(audit.EntityType, Is.EqualTo("Delivery"));
            Assert.That(audit.EntityId, Is.EqualTo("42"));
            Assert.That(audit.UserId, Is.EqualTo("user-1"));
            Assert.That(audit.OccurredAtUtc, Is.EqualTo(NowUtc));
            Assert.That(audit.OldValues, Is.EqualTo("{\"status\":\"Pending\"}"));
            Assert.That(audit.NewValues, Is.EqualTo("{\"status\":\"Cancelled\"}"));
            Assert.That(audit.Reason, Is.EqualTo("Entrega na torre errada"));
        });
    }

    [Test]
    public void Should_BuildUserCreatedEvent_When_UserCreated()
    {
        // Act
        var audit = AuditEvent.ForUserCreated("admin-1", "user-9", NowUtc, "Operator");

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(audit.Action, Is.EqualTo(AuditAction.UserCreated));
            Assert.That(audit.EntityType, Is.EqualTo("User"));
            Assert.That(audit.EntityId, Is.EqualTo("user-9"));
            Assert.That(audit.UserId, Is.EqualTo("admin-1"));
            Assert.That(audit.OccurredAtUtc, Is.EqualTo(NowUtc));
            Assert.That(audit.OldValues, Is.Null);
            Assert.That(audit.NewValues, Is.EqualTo("{\"role\":\"Operator\",\"active\":true}"));
            Assert.That(audit.Reason, Is.Null);
        });
    }

    [Test]
    public void Should_BuildDeactivatedEvent_When_UserDeactivated()
    {
        // Act
        var audit = AuditEvent.ForUserDeactivated("admin-1", "user-9", NowUtc);

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(audit.Action, Is.EqualTo(AuditAction.UserDeactivated));
            Assert.That(audit.EntityType, Is.EqualTo("User"));
            Assert.That(audit.EntityId, Is.EqualTo("user-9"));
            Assert.That(audit.UserId, Is.EqualTo("admin-1"));
            Assert.That(audit.OldValues, Is.EqualTo("{\"active\":true}"));
            Assert.That(audit.NewValues, Is.EqualTo("{\"active\":false}"));
        });
    }

    [Test]
    public void Should_BuildReactivatedEvent_When_UserReactivated()
    {
        // Act
        var audit = AuditEvent.ForUserReactivated("admin-1", "user-9", NowUtc);

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(audit.Action, Is.EqualTo(AuditAction.UserReactivated));
            Assert.That(audit.OldValues, Is.EqualTo("{\"active\":false}"));
            Assert.That(audit.NewValues, Is.EqualTo("{\"active\":true}"));
        });
    }

    [Test]
    public void Should_BuildRoleChangedEvent_When_RoleChanged()
    {
        // Act
        var audit = AuditEvent.ForUserRoleChanged("admin-1", "user-9", NowUtc, "Operator", "Admin");

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(audit.Action, Is.EqualTo(AuditAction.UserRoleChanged));
            Assert.That(audit.OldValues, Is.EqualTo("{\"role\":\"Operator\"}"));
            Assert.That(audit.NewValues, Is.EqualTo("{\"role\":\"Admin\"}"));
        });
    }

    [Test]
    public void Should_BuildPasswordResetEventWithoutValues_When_PasswordReset()
    {
        // Act
        var audit = AuditEvent.ForUserPasswordReset("admin-1", "user-9", NowUtc);

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(audit.Action, Is.EqualTo(AuditAction.UserPasswordReset));
            Assert.That(audit.EntityId, Is.EqualTo("user-9"));
            Assert.That(audit.OldValues, Is.Null);
            Assert.That(audit.NewValues, Is.Null);
        });
    }

    [TestCase("")]
    [TestCase("   ")]
    public void Should_Throw_When_TargetUserIdIsBlank(string targetUserId)
    {
        Assert.Throws<ArgumentException>(() => AuditEvent.ForUserDeactivated("admin-1", targetUserId, NowUtc));
    }
}
