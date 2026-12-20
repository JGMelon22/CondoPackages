using CondoPackages.Web.Models.Domain.Users;
using CondoPackages.Web.Models.ViewModels.Users;

namespace CondoPackages.Tests.Users;

public class UserStatusExtensionsTests
{
    private static readonly DateTimeOffset NowUtc = new(2026, 11, 29, 12, 0, 0, TimeSpan.Zero);

    private static UserStatus Resolve(DateTimeOffset? lockoutEnd)
    {
        return lockoutEnd.ToUserStatus(NowUtc);
    }

    [Test]
    public void Should_BeActive_WhenLockOutEndIsNull()
    {
        Assert.That(Resolve(null), Is.EqualTo(UserStatus.Active));
    }

    [TestCase(-5)]
    [TestCase(0)]
    public void Should_BeActive_When_LockoutEndIsNotAfterNow(int minutesFromNow)
    {
        Assert.That(Resolve(NowUtc.AddMinutes(minutesFromNow)), Is.EqualTo(UserStatus.Active));
    }

    [Test]
    public void Should_BeTemporarilyLocked_When_LockoutEndIsShortlyInTheFuture()
    {
        Assert.That(Resolve(NowUtc.AddMinutes(5)), Is.EqualTo(UserStatus.TemporarilyLocked));
    }

    [Test]
    public void Should_BeDeactivated_When_LockoutEndIsDeactivatedUntil()
    {
        Assert.That(Resolve(UserLockout.DeactivatedUntil), Is.EqualTo(UserStatus.Deactivated));
    }
}
