using CondoPackages.Web.Models.Domain.Users;
using CondoPackages.Web.Models.ViewModels.Users;

namespace CondoPackages.Tests.Users;

public class RolesTests
{
    [Test]
    public void Should_ListOnlyConcreteRoles_When_ListingAssignableRoles()
    {
        // Assert
        Assert.That(Roles.Assignable, Is.EquivalentTo(["Admin", "Operator"]));
    }
}
