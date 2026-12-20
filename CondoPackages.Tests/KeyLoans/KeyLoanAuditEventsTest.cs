using CondoPackages.Web.Models.Domain.Audit;
using CondoPackages.Web.Models.ViewModels.Audit;
using CondoPackages.Web.Models.Domain.KeyLoans;
using CondoPackages.Web.Models.ViewModels.KeyLoans;

namespace CondoPackages.Tests.Audit;

public class KeyLoanAuditEventsTest
{
    private static readonly DateTime NowUtc = new(2026, 12, 18, 12, 0, 0, 0, DateTimeKind.Utc);

    private static KeyLoan LoanWithId(int id)
    {
        var loan = KeyLoan.PickUp(KeyArea.Barbecue, "1203", "Maria", "user-1", NowUtc);
        loan.Id = id;
        return loan;
    }

    [Test]
    public void Should_BuildPickedUpEventWithoutResidentName_When_KeyPickedUp()
    {
        // Arrange
        var loan = LoanWithId(7);

        // Act
        var audit = AuditEvent.ForKeyLoanPickedUp(loan, "user-1", NowUtc);

        // Assert
        Assert.Multiple(() =>
                        {
                            Assert.That(audit.Action, Is.EqualTo(AuditAction.KeyLoanPickedUp));
                            Assert.That(audit.EntityType, Is.EqualTo("KeyLoan"));
                            Assert.That(audit.EntityId, Is.EqualTo("7"));
                            Assert.That(audit.UserId, Is.EqualTo("user-1"));
                            Assert.That(audit.OccurredAtUtc, Is.EqualTo(NowUtc));
                            Assert.That(audit.OldValues, Is.Null);
                            Assert.That(audit.NewValues,
                        Is.EqualTo("{\"area\":\"Barbecue\",\"apartment\":\"1203\",\"status\":\"PickedUp\"}"));
                            Assert.That(audit.NewValues, Does.Not.Contain("Maria"));
                            Assert.That(audit.Reason, Is.Null);
                        });
    }

    [Test]
    public void Should_BuildReturnedEvent_When_KeyReturned()
    {
        // Arrange
        var loan = LoanWithId(7);

        // Act
        var audit = AuditEvent.ForKeyLoanReturned(loan, "user-2", NowUtc);

        // Assert
        Assert.Multiple(() =>
                        {
                            Assert.That(audit.Action, Is.EqualTo(AuditAction.KeyLoanReturned));
                            Assert.That(audit.EntityType, Is.EqualTo("KeyLoan"));
                            Assert.That(audit.EntityId, Is.EqualTo("7"));
                            Assert.That(audit.UserId, Is.EqualTo("user-2"));
                            Assert.That(audit.OldValues, Is.EqualTo("{\"status\":\"PickedUp\"}"));
                            Assert.That(audit.NewValues, Is.EqualTo("{\"status\":\"Returned\"}"));
                            Assert.That(audit.Reason, Is.Null);
                        });
    }

    [Test]
    public void Should_BuildCancelledEventWithReason_When_LoanCancelled()
    {
        // Arrange
        var loan = LoanWithId(7);

        // Act
        var audit = AuditEvent.ForKeyLoanCancelled(loan, "user-2", NowUtc, "Registrado por engano");

        // Assert
        Assert.Multiple(() =>
                        {
                            Assert.That(audit.Action, Is.EqualTo(AuditAction.KeyLoanCancelled));
                            Assert.That(audit.EntityType, Is.EqualTo("KeyLoan"));
                            Assert.That(audit.EntityId, Is.EqualTo("7"));
                            Assert.That(audit.OldValues, Is.EqualTo("{\"status\":\"PickedUp\"}"));
                            Assert.That(audit.NewValues, Is.EqualTo("{\"status\":\"Cancelled\"}"));
                            Assert.That(audit.Reason, Is.EqualTo("Registrado por engano"));
                        });
    }

    [Test]
    public void Should_Throw_When_LoanHasNoId()
    {
        // Arrange
        var loan = KeyLoan.PickUp(KeyArea.Barbecue, "1203", "Maria", "user-1", NowUtc);

        // Act + Assert
        Assert.Throws<InvalidOperationException>(() => { AuditEvent.ForKeyLoanPickedUp(loan, "user-1", NowUtc); });
    }
}
