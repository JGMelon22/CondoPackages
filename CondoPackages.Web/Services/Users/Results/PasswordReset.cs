namespace CondoPackages.Web.Services.Users.Results;

public sealed record PasswordReset(string UserName, string TemporaryPassword);
