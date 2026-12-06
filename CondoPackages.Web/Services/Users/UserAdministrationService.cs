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
                _ => Unexpected("criar usuário", createResult, actorUserId)
            };
        }

        var roleResult = await userManager.AddToRoleAsync(user, role);
        if (!roleResult.Succeeded)
            return Unexpected("criar usuário", roleResult, actorUserId);

        dbContext.AuditEvents.Add(AuditEvent.ForUserCreated(actorUserId, user.Id, nowUtc, role));
        await dbContext.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return new UserCreated(user.Id, temporaryPassword);
    }

    public async Task<DeactivateUserOutcome> DeactivateAsync(
        string actorUserId, string targetUserId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);
        ArgumentException.ThrowIfNullOrWhiteSpace(targetUserId);

        if (actorUserId == targetUserId)
            return new CannotActOnOwnAccount();

        var nowUtc = DateTime.UtcNow;

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var target = await userManager.FindByIdAsync(targetUserId);
        if (target is null)
            return new UserNotFound();

        if (target.LockoutEnd.ToUserStatus(nowUtc) == UserStatus.Deactivated)
            return new AlreadyDeactivated();

        var targetIsFunctionalAdmin = await userManager.IsInRoleAsync(target, Roles.Admin);
        if (targetIsFunctionalAdmin)
        {
            var admins = await userManager.GetUsersInRoleAsync(Roles.Admin);
            var functionalAdminCount = admins.Count(a => a.LockoutEnd.ToUserStatus(nowUtc) != UserStatus.Deactivated);

            if (!LastAdministratorRule.IsRemovalAllowed(targetIsFunctionalAdmin, functionalAdminCount))
                return new LastFunctionalAdmin();
        }

        var lockoutResult = await userManager.SetLockoutEndDateAsync(target, UserLockout.DeactivatedUntil);
        if (!lockoutResult.Succeeded)
            return Unexpected("desativar usuário", lockoutResult, actorUserId);

        // Invalida o cookie já emitido: na próxima revalidação (1 minuto) a sessão cai.
        var stampResult = await userManager.UpdateSecurityStampAsync(target);
        if (!stampResult.Succeeded)
            return Unexpected("desativar usuário", stampResult, actorUserId);

        dbContext.AuditEvents.Add(AuditEvent.ForUserDeactivated(actorUserId, target.Id, nowUtc));
        await dbContext.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return new UserDeactivated();
    }

    public async Task<ReactivateUserOutcome> ReactivateAsync(
        string actorUserId, string targetUserId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);
        ArgumentException.ThrowIfNullOrWhiteSpace(targetUserId);

        // Quem acabou de ser desativado ainda pode ter um cookie válido por alguns instantes:
        // sem esta recusa, ele poderia se reativar sozinho.
        if (actorUserId == targetUserId)
            return new CannotActOnOwnAccount();

        var nowUtc = DateTime.UtcNow;

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var target = await userManager.FindByIdAsync(targetUserId);
        if (target is null)
            return new UserNotFound();

        // Só reativa quem está desativado. 
        if (target.LockoutEnd.ToUserStatus(nowUtc) != UserStatus.Deactivated)
            return new NotDeactivated();

        var lockoutResult = await userManager.SetLockoutEndDateAsync(target, null);
        if (!lockoutResult.Succeeded)
            return Unexpected("reativar usuário", lockoutResult, actorUserId);

        // A conta não volta com tentativas de login falhas acumuladas.
        var resetResult = await userManager.ResetAccessFailedCountAsync(target);
        if (!resetResult.Succeeded)
            return Unexpected("reativar usuário", resetResult, actorUserId);

        dbContext.AuditEvents.Add(AuditEvent.ForUserReactivated(actorUserId, target.Id, nowUtc));
        await dbContext.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return new UserReactivated();
    }

    private UnexpectedFailure Unexpected(string operation, IdentityResult result, string actorUserId)
    {
        logger.LogError(
            "Falha inesperada ao {Operation} (ação de {ActorUserId}). Códigos: {Codes}",
            operation, actorUserId, string.Join(", ", result.Errors.Select(e => e.Code)));

        return new UnexpectedFailure();
    }
}