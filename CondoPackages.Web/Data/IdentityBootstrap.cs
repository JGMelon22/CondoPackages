using CondoPackages.Web.Models.Domain.Users;
using CondoPackages.Web.Models.ViewModels.Users;
using Microsoft.AspNetCore.Identity;

namespace CondoPackages.Web.Data;

public static class IdentityBootstrap
{
    public static async Task RunAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var sp = scope.ServiceProvider;

        var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("IdentityBootstrap");
        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();
        var config = sp.GetRequiredService<IConfiguration>();

        foreach (var role in new[] { Roles.Admin, Roles.Operator })
        {
            if (await roleManager.RoleExistsAsync(role))
                continue;

            var created = await roleManager.CreateAsync(new IdentityRole(role));

            if (!created.Succeeded)
                throw new InvalidOperationException(
                    $"Não foi possível criar o papel '{role}'. Códigos: {ErrorCodes(created)}");
        }

        var admins = await userManager.GetUsersInRoleAsync(Roles.Admin);
        if (admins.Count > 0)
            return;

        var userName = config["Bootstrap:AdminUserName"];
        var password = config["Bootstrap:AdminPassword"];

        if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(password))
        {
            logger.LogWarning(
                "Nenhum administrador existe e Bootstrap:AdminUserName/Bootstrap:AdminPassword não foram informados. Nenhum administrador foi criado.");
            return;
        }

        var user = new ApplicationUser { UserName = userName.Trim() };

        var createResult = await userManager.CreateAsync(user, password);
        if (!createResult.Succeeded)
        {
            logger.LogError(
                "Não foi possível criar o administrador inicial. Códigos: {Codes}",
                ErrorCodes(createResult));
            return;
        }

        var roleResult = await userManager.AddToRoleAsync(user, Roles.Admin);
        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(user);
            logger.LogError(
                "Não foi possível atribuir o papel Admin. O usuário foi removido. Códigos: {Codes}",
                ErrorCodes(roleResult));
            return;
        }

        logger.LogInformation("Administrador inicial criado. Remova Bootstrap:AdminPassword do ambiente.");
    }

    private static string ErrorCodes(IdentityResult result)
    {
        return string.Join(", ", result.Errors.Select(e => e.Code));
    }
}