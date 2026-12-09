using CondoPackages.Web.Models.Users;

namespace CondoPackages.Web.Services.Users;

public union ResetPasswordOutcome(PasswordReset, UserNotFound, CannotActOnOwnAccount, UnexpectedFailure);