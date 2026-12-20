namespace CondoPackages.Web.Services.Users;

public class LastAdministratorRule : ILastAdministratorRule
{
    public bool IsRemovalAllowed(bool targetIsFunctionalAdmin, int functionAdminCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(functionAdminCount);

        return !targetIsFunctionalAdmin || functionAdminCount > 1;
    }
}