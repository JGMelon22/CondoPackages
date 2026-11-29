using Microsoft.AspNetCore.Identity;

namespace CondoPackages.Web.Models.Users;

public class ApplicationUser : IdentityUser
{
 public bool MustChangePassword { get; set; }   
}