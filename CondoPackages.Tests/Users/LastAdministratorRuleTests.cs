using CondoPackages.Web.Services.Users;

namespace CondoPackages.Tests.Users;

public class LastAdministratorRuleTests
{
    [TestCase(0)]
    [TestCase(1)]
    public void Should_AllowRemoval_When_TargetIsNotFunctionalAdmin(int functionalAdminCount)
    {
        // Act
        var allowed = LastAdministratorRule.IsRemovalAllowed(false, functionalAdminCount);

        // Assert
        Assert.That(allowed, Is.True);
    }

    [Test]
    public void Should_RefuseRemoval_When_TargetIsTheOnlyFunctionalAdmin()
    {
        // Act
        var allowed = LastAdministratorRule.IsRemovalAllowed(true, 1);

        // Assert
        Assert.That(allowed, Is.False);
    }

    [TestCase(2)]
    [TestCase(5)]
    public void Should_AllowRemoval_When_AnotherFunctionalAdminRemains(int functionalAdminCount)
    {
        // Act
        var allowed = LastAdministratorRule.IsRemovalAllowed(true, functionalAdminCount);

        // Assert
        Assert.That(allowed, Is.True);
    }

    [Test]
    public void Should_Throw_When_CountIsNegative()
    {
        // Act & Assert
        Assert.That(() => LastAdministratorRule.IsRemovalAllowed(true, -1),
            Throws.TypeOf<ArgumentOutOfRangeException>());
    }
}
