namespace CondoPackages.Web.Services.Users.Results;

public union ChangeOwnPasswordOutcome(PasswordChanged, WrongCurrentPassword, WeakPassword, NewPasswordSameAsCurrent, UserNotFound, UnexpectedFailure);
