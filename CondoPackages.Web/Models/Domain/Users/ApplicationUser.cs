using Microsoft.AspNetCore.Identity;

namespace CondoPackages.Web.Models.Domain.Users;

public class ApplicationUser : IdentityUser
{
    public bool MustChangePassword { get; set; }
}