namespace CondoPackages.Web.Services.Users.Results;

public union CreateUserOutcome(UserCreated, InvalidRole, InvalidUserName, DuplicateUserName, UnexpectedFailure);
