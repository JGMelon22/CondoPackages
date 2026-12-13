using CondoPackages.Web.Models.Users;

namespace CondoPackages.Web.Services.Users.Results;

public union ResetPasswordOutcome(PasswordReset, UserNotFound, CannotActOnOwnAccount, UnexpectedFailure);
