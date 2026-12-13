namespace CondoPackages.Web.Services.Users.Results;

public sealed record UserCreated(string UserId, string TemporaryPassword)
{
    public override string ToString()
    {
        return $"{nameof(UserCreated)} {{ UserId = {UserId} }}";
    }
}
