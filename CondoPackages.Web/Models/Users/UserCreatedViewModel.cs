namespace CondoPackages.Web.Models.Users;

public record UserCreatedViewModel(string UserName, string Role, string TemporaryPassword)
{
    public override string ToString()
    {
        return $"{nameof(UserCreatedViewModel)} {{UserName = {UserName}, Role = {Role}}}";
    }
}