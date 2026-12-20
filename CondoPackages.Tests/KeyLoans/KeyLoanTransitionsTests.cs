using CondoPackages.Web.Models.Domain.KeyLoans;
using CondoPackages.Web.Models.ViewModels.KeyLoans;

namespace CondoPackages.Tests.KeyLoans;

public class KeyLoanTransitionsTests
{
    private static readonly DateTime NowUtc = new(2026, 12, 18, 12, 0, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime LaterUtc = NowUtc.AddHours(1);

    private static KeyLoan NewLoan()
    {
        return KeyLoan.PickUp(KeyArea.PartyRoom, "1203", "Maria", "user-1", NowUtc);
    }

    private static KeyLoan LoanIn(KeyLoanStatus status)
    {
        var loan = NewLoan();

        if (status == KeyLoanStatus.Returned)
            loan.TryReturn("user-1", NowUtc);

        if (status == KeyLoanStatus.Cancelled)
            loan.TryCancel("Registrado por engano", "user-1", NowUtc);

        return loan;
    }

    [Test]
    public void Should_StartActiveInArea_When_KeyPickedUp()
    {
        // Act
        var loan = NewLoan();

        // Assert
        Assert.Multiple(() =>
                        {
                            Assert.That(loan.Status, Is.EqualTo(KeyLoanStatus.PickedUp));
                            Assert.That(loan.Area, Is.EqualTo(KeyArea.PartyRoom));
                            Assert.That(loan.ActiveArea, Is.EqualTo(KeyArea.PartyRoom));
                            Assert.That(loan.Apartment, Is.EqualTo("1203"));
                            Assert.That(loan.ResidentName, Is.EqualTo("Maria"));
                            Assert.That(loan.PickedUpAtUtc, Is.EqualTo(NowUtc));
                            Assert.That(loan.PickedUpByUserId, Is.EqualTo("user-1"));
                            Assert.That(loan.ReturnedAtUtc, Is.Null);
                            Assert.That(loan.ReturnedByUserId, Is.Null);
                            Assert.That(loan.CancelledAtUtc, Is.Null);
                            Assert.That(loan.CancelledByUserId, Is.Null);
                            Assert.That(loan.CancellationReason, Is.Null);
                        });
    }

    [Test]
    public void Should_ReturnAndReleaseArea_When_PickedUp()
    {
        // Arrange
        var loan = NewLoan();

        // Act
        var result = loan.TryReturn("user-2", LaterUtc);

        // Assert
        Assert.Multiple(() =>
                        {
                            Assert.That(result, Is.True);
                            Assert.That(loan.Status, Is.EqualTo(KeyLoanStatus.Returned));
                            Assert.That(loan.ActiveArea, Is.Null);
                            Assert.That(loan.Area, Is.EqualTo(KeyArea.PartyRoom));
                            Assert.That(loan.ReturnedAtUtc, Is.EqualTo(LaterUtc));
                            Assert.That(loan.ReturnedByUserId, Is.EqualTo("user-2"));
                            Assert.That(loan.CancelledAtUtc, Is.Null);
                            Assert.That(loan.CancelledByUserId, Is.Null);
                            Assert.That(loan.CancellationReason, Is.Null);
                        });
    }

    [Test]
    public void Should_CancelAndReleaseArea_When_PickedUp()
    {
        // Arrange
        var loan = NewLoan();

        // Act
        var result = loan.TryCancel("Registrado por engano", "user-2", LaterUtc);

        // Assert
        Assert.Multiple(() =>
                        {
                            Assert.That(result, Is.True);
                            Assert.That(loan.Status, Is.EqualTo(KeyLoanStatus.Cancelled));
                            Assert.That(loan.ActiveArea, Is.Null);
                            Assert.That(loan.Area, Is.EqualTo(KeyArea.PartyRoom));
                            Assert.That(loan.CancelledAtUtc, Is.EqualTo(LaterUtc));
                            Assert.That(loan.CancelledByUserId, Is.EqualTo("user-2"));
                            Assert.That(loan.CancellationReason, Is.EqualTo("Registrado por engano"));
                            Assert.That(loan.ReturnedAtUtc, Is.Null);
                            Assert.That(loan.ReturnedByUserId, Is.Null);
                        });
    }

    [TestCase(KeyLoanStatus.Returned)]
    [TestCase(KeyLoanStatus.Cancelled)]
    public void Should_RefuseReturn_When_NotPickedUp(KeyLoanStatus status)
    {
        // Arrange
        var loan = LoanIn(status);
        var returnedBy = loan.ReturnedByUserId;
        var returnedAt = loan.ReturnedAtUtc;

        // Act
        var result = loan.TryReturn("user-2", LaterUtc);

        // Assert
        Assert.Multiple(() =>
                        {
                            Assert.That(result, Is.False);
                            Assert.That(loan.Status, Is.EqualTo(status));
                            Assert.That(loan.ActiveArea, Is.Null);
                            Assert.That(loan.ReturnedByUserId, Is.EqualTo(returnedBy));
                            Assert.That(loan.ReturnedAtUtc, Is.EqualTo(returnedAt));
                        });
    }

    [TestCase(KeyLoanStatus.Returned)]
    [TestCase(KeyLoanStatus.Cancelled)]
    public void Should_RefuseCancellation_When_NotPickedUp(KeyLoanStatus status)
    {
        // Arrange
        var loan = LoanIn(status);
        var cancelledBy = loan.CancelledByUserId;
        var reason = loan.CancellationReason;

        // Act
        var result = loan.TryCancel("Outro motivo", "user-2", LaterUtc);

        // Assert
        Assert.Multiple(() =>
                        {
                            Assert.That(result, Is.False);
                            Assert.That(loan.Status, Is.EqualTo(status));
                            Assert.That(loan.ActiveArea, Is.Null);
                            Assert.That(loan.CancelledByUserId, Is.EqualTo(cancelledBy));
                            Assert.That(loan.CancellationReason, Is.EqualTo(reason));
                        });
    }
}
