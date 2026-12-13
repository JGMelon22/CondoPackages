using CondoPackages.Web.Services.Users;

namespace CondoPackages.Web.Services.Users.Results;

public union ChangeRoleOutcome(UserRoleChanged, RoleUnchanged, InvalidRole, UserNotFound, CannotActOnOwnAccount,
    LastFunctionalAdmin, UnexpectedFailure);
