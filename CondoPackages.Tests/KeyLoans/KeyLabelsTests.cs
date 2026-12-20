using CondoPackages.Web.Models.Domain.KeyLoans;
using CondoPackages.Web.Models.ViewModels.KeyLoans;

namespace CondoPackages.Tests.KeyLoans;

public class KeyLabelsTests
{
    [Test]
    public void Should_HaveLabelForEveryValue_When_KeyAreaListed()
    {
        foreach (var area in Enum.GetValues<KeyArea>())
            Assert.That(area.ToLabel(), Is.Not.EqualTo(area.ToString()), $"KeyArea.{area} sem rótulo.");
    }

    [Test]
    public void Should_HaveLabelForEveryValue_When_KeyLoanStatusListed()
    {
        foreach (var status in Enum.GetValues<KeyLoanStatus>())
            Assert.That(status.ToLabel(), Is.Not.EqualTo(status.ToString()), $"KeyLoanStatus.{status} sem rótulo.");
    }
}
