using CondoPackages.Web.Models.Users;

namespace CondoPackages.Web.Services.Users;

public union ReactivateUserOutcome(UserReactivated, UserNotFound, CannotActOnOwnAccount, NotDeactivated, UnexpectedFailure);