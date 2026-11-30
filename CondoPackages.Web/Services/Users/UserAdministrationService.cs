using CondoPackages.Web.Data;
using CondoPackages.Web.Models.Audit;
using CondoPackages.Web.Models.Users;
using Microsoft.AspNetCore.Identity;

namespace CondoPackages.Web.Services.Users;

public class UserAdministrationService(
    AppDbContext dbContext,
    UserManager<ApplicationUser> userManager,
    ILogger<UserAdministrationService> logger)
{
    public async Task<CreateUserOutcome> CreateAsync(
        string actorUserId, string userName, string role, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);
        ArgumentException.ThrowIfNullOrWhiteSpace(userName);

        if (!Roles.Assignable.Contains(role))
            return new InvalidRole();

        var temporaryPassword = TemporaryPasswordGenerator.Generate();
        var nowUtc = DateTime.UtcNow;

        var user = new ApplicationUser { UserName = userName.Trim(), MustChangePassword = true };

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var createResult = await userManager.CreateAsync(user, temporaryPassword);
        if (!createResult.Succeeded)
        {
            // O serviço é a fronteira: traduz o vocabulário do Identity para o nosso.
            var code = createResult.Errors.FirstOrDefault()?.Code;

            return code switch
            {
                nameof(IdentityErrorDescriber.DuplicateUserName) => new DuplicateUserName(),
                nameof(IdentityErrorDescriber.InvalidUserName) => new InvalidUserName(),
                _ => Unexpected(createResult, actorUserId)
            };
        }

        var roleResult = await userManager.AddToRoleAsync(user, role);
        if (!roleResult.Succeeded)
            return Unexpected(roleResult, actorUserId);

        dbContext.AuditEvents.Add(AuditEvent.ForUserCreated(actorUserId, user.Id, nowUtc, role));
        await dbContext.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return new UserCreated(user.Id, temporaryPassword);
    }

    private UnexpectedFailure Unexpected(IdentityResult result, string actorUserId)
    {
        logger.LogError(
            "Falha inesperada ao criar usuário (ação de {ActorUserId}). Códigos: {Codes}",
            actorUserId, string.Join(", ", result.Errors.Select(e => e.Code)));

        return new UnexpectedFailure();
    }
}