using CondoPackages.Web.Models.Users;

namespace CondoPackages.Web.Services.Users.Results;

public union ReactivateUserOutcome(UserReactivated, UserNotFound, CannotActOnOwnAccount, NotDeactivated, UnexpectedFailure);
