namespace CondoPackages.Web.Models.Domain.Users;

public static class UserLockout
{
    public static readonly DateTimeOffset DeactivatedUntil = new(9999, 12, 31, 0, 0, 0, TimeSpan.Zero);
}