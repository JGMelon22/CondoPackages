using CondoPackages.Web.Models.Domain.Users;
using CondoPackages.Web.Models.ViewModels.Users;

namespace CondoPackages.Web.Services.Users.Results;

public union ReactivateUserOutcome(UserReactivated, UserNotFound, CannotActOnOwnAccount, NotDeactivated, UnexpectedFailure);
