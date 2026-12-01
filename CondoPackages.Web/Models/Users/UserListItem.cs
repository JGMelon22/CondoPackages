namespace CondoPackages.Web.Models.Users;

public record UserListItem
{
    public string Id { get; init; } = string.Empty;
    public string UserName { get; init; } = string.Empty;
    public string? Role { get; init; } 
    public UserStatus Status { get; init; }
    public bool  MustChangePassword { get; init; }
}