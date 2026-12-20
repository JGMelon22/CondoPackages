using CondoPackages.Web.Models.Domain.KeyLoans;
using CondoPackages.Web.Models.ViewModels.KeyLoans;

namespace CondoPackages.Tests.KeyLoans;

public class KeyLoanReportPeriodTests
{
    [Test]
    public void Should_BeValid_When_FromEqualsTo()
    {
        // Arrange
        var day = new DateOnly(2026, 12, 19);

        // Act
        var result = KeyLoanReportPeriod.IsValid(day, day);

        // Assert
        Assert.That(result, Is.True);
    }

    [Test]
    public void Should_BeValid_When_PeriodHasExactly366Days()
    {
        var from = new DateOnly(2024, 1, 1);
        var to = new DateOnly(2024, 12, 31);

        // Act
        var result = KeyLoanReportPeriod.IsValid(from, to);

        // Assert
        Assert.That(result, Is.True);
    }

    [Test]
    public void Should_BeInvalid_When_PeriodHas367Days()
    {
        // Arrange
        var from = new DateOnly(2024, 1, 1);
        var to = new DateOnly(2025, 1, 1);

        // Act
        var result = KeyLoanReportPeriod.IsValid(from, to);

        // Assert
        Assert.That(result, Is.False);
    }

    [Test]
    public void Should_BeInvalid_When_FromIsAfterTo()
    {
        // Arrange
        var from = new DateOnly(2026, 12, 19);
        var to = new DateOnly(2026, 12, 18);

        // Act
        var result = KeyLoanReportPeriod.IsValid(from, to);

        // Assert
        Assert.That(result, Is.False);
    }
}
