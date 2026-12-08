using CondoPackages.Web.Services.Users;

namespace CondoPackages.Web.Models.Users;

public union ChangeOwnPasswordOutcome(PasswordChanged, WrongCurrentPassword, WeakPassword, NewPasswordSameAsCurrent, UserNotFound, UnexpectedFailure);