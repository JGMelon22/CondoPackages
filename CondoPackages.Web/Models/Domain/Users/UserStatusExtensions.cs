namespace CondoPackages.Web.Models.Domain.Users;

public static class UserStatusExtensions
{
    public static UserStatus ToUserStatus(this DateTimeOffset? lockoutEnd, DateTimeOffset nowUtc)
    {
        if (lockoutEnd is not { } end || end <= nowUtc)
            return UserStatus.Active;

        return end >= UserLockout.DeactivatedUntil
            ? UserStatus.Deactivated
            : UserStatus.TemporarilyLocked;
    }

    public static string ToLabel(this UserStatus status)
    {
        return status switch
        {
            UserStatus.Active => "Ativo",
            UserStatus.Deactivated => "Desativado",
            UserStatus.TemporarilyLocked => "Bloqueado temporariamente",
            _ => status.ToString()
        };
    }
}