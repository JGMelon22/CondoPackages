namespace CondoPackages.Web.Models.Domain.Users;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Operator = "Operator";

    public const string OperatorOrAdmin = Operator + "," + Admin;

    public static IReadOnlyCollection<string> Assignable { get; } = [Admin, Operator];

    public static string ToLabel(string? role)
    {
        return role switch
        {
            Admin => "Admin",
            Operator => "Operator",
            null => "-",
            _ => role
        };
    }
}