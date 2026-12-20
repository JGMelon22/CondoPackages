using CondoPackages.Web.Models.Domain.Users;
using CondoPackages.Web.Models.ViewModels.Users;

namespace CondoPackages.Web.Services.Users.Results;

public union ResetPasswordOutcome(PasswordReset, UserNotFound, CannotActOnOwnAccount, UnexpectedFailure);
