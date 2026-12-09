namespace CondoPackages.Web.Models.Users;

public record PasswordResetViewModel(string UserName, string TemporaryPassword)
{
    public override string ToString()
    {
        return $"{nameof(PasswordResetViewModel)} {{ UserName = {UserName} }}";
    }
}