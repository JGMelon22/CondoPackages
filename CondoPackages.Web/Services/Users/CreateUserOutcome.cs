namespace CondoPackages.Web.Services.Users;

public union CreateUserOutcome(UserCreated, InvalidRole, InvalidUserName, DuplicateUserName, UnexpectedFailure);