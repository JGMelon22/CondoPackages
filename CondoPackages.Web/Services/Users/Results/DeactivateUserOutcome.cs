using CondoPackages.Web.Models.Domain.Users;
using CondoPackages.Web.Models.ViewModels.Users;

namespace CondoPackages.Web.Services.Users.Results;

public union DeactivateUserOutcome(UserDeactivated, UserNotFound, CannotActOnOwnAccount, LastFunctionalAdmin, AlreadyDeactivated, UnexpectedFailure);
