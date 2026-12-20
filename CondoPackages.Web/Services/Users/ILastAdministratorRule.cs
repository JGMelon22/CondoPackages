namespace CondoPackages.Web.Services.Users;

public interface ILastAdministratorRule
{
    bool IsRemovalAllowed(bool targetIsFunctionalAdmin, int functionAdminCount);
}
