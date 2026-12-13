namespace CondoPackages.Web.Services.Users.Results;

public sealed record PasswordReset(string UserName, string TemporaryPassword)
{
    public override string ToString()
    {
        return $"{nameof(PasswordReset)} {{ UserName = {UserName} }}";
    }
}
