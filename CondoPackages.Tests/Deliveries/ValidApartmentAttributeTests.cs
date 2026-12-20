using CondoPackages.Web.Models.Domain.Deliveries;
using CondoPackages.Web.Models.ViewModels.Deliveries;
using CondoPackages.Web.Models.Domain.Common;

namespace CondoPackages.Tests.Deliveries;

public class ValidApartmentAttributeTests
{
    [TestCase("201", true)]
    [TestCase("1506", true)]
    [TestCase("Cobertura", true)]
    [TestCase("", true)]
    [TestCase(null, true)]
    [TestCase("101", false)]
    [TestCase("2007", false)]
    public void Should_MatchCatalog_When_ApartmentIsValidated(string? apartment, bool expected)
    {
        // Arrange
        var attribute = new ValidApartmentAttribute();

        // Act
        var result = attribute.IsValid(apartment);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }
}
