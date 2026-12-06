using CondoPackages.Web.Models.Users;

namespace CondoPackages.Web.Services.Users;

public union DeactivateUserOutcome(UserDeactivated, UserNotFound, CannotActOnOwnAccount, LastFunctionalAdmin, AlreadyDeactivated, UnexpectedFailure);