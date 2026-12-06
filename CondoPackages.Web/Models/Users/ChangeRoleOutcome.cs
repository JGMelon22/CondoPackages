using CondoPackages.Web.Services.Users;

namespace CondoPackages.Web.Models.Users;

public union ChangeRoleOutcome(UserRoleChanged, RoleUnchanged, InvalidRole, UserNotFound, CannotActOnOwnAccount,
    LastFunctionalAdmin, UnexpectedFailure);