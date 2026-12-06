namespace CondoPackages.Web.Services.Users;

public static class LastAdministratorRule
{
    public static bool IsRemovalAllowed(bool targetIsFunctionalAdmin, int functionAdminCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(functionAdminCount);

        return !targetIsFunctionalAdmin || functionAdminCount > 1;
    }
}