using CondoPackages.Web.Data;
using CondoPackages.Web.Models.Domain.Audit;
using CondoPackages.Web.Models.ViewModels.Audit;
using CondoPackages.Web.Models.Domain.Users;
using CondoPackages.Web.Models.ViewModels.Users;
using CondoPackages.Web.Services.Users.Results;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CondoPackages.Web.Services.Users;

public class UserAdministrationService(
    AppDbContext dbContext,
    UserManager<ApplicationUser> userManager,
    ILogger<UserAdministrationService> logger,
    ILastAdministratorRule lastAdministratorRule,
    ITemporaryPasswordGenerator temporaryPasswordGenerator) : IUserAdministrationService
{
    public async Task<List<UserListItem>> ListAsync(CancellationToken cancellationToken = default)
    {
        var nowUtc = DateTimeOffset.UtcNow;

        var rows = await dbContext.Users
            .AsNoTracking()
            .OrderBy(u => u.UserName)
            .ThenBy(u => u.Id)
            .Select(u => new
            {
                u.Id,
                u.UserName,
                u.LockoutEnd,
                u.MustChangePassword,
                Role = (from ur in dbContext.UserRoles
                        join r in dbContext.Roles on ur.RoleId equals r.Id
                        where ur.UserId == u.Id
                        orderby r.Name
                        select r.Name).FirstOrDefault()
            })
            .ToListAsync(cancellationToken);

        return rows
            .Select(r => new UserListItem
            {
                Id = r.Id,
                UserName = r.UserName ?? string.Empty,
                Role = r.Role,
                Status = r.LockoutEnd.ToUserStatus(nowUtc),
                MustChangePassword = r.MustChangePassword
            })
            .ToList();
    }

    public async Task<UserActionTargetOutcome> GetActionTargetAsync(
        string actorUserId, string targetUserId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);
        ArgumentException.ThrowIfNullOrWhiteSpace(targetUserId);

        if (actorUserId == targetUserId)
            return new CannotActOnOwnAccount();

        var target = await GetTargetSummaryAsync(targetUserId, cancellationToken);
        return target is null ? new UserNotFound() : target;
    }

    public async Task<UserActionTarget?> GetTargetSummaryAsync(
        string targetUserId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(targetUserId);

        return await dbContext.Users
            .AsNoTracking()
            .Where(u => u.Id == targetUserId)
            .Select(u => new UserActionTarget(
                u.Id,
                u.UserName ?? string.Empty,
                (from ur in dbContext.UserRoles
                 join r in dbContext.Roles on ur.RoleId equals r.Id
                 where ur.UserId == u.Id
                 orderby r.Name
                 select r.Name).FirstOrDefault()))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<CreateUserOutcome> CreateAsync(
        string actorUserId, string userName, string role, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);
        ArgumentException.ThrowIfNullOrWhiteSpace(userName);

        if (!Roles.Assignable.Contains(role))
            return new InvalidRole();

        var temporaryPassword = temporaryPasswordGenerator.Generate();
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
            var functionalAdminCount = await CountFunctionalAdminsAsync(nowUtc);

            if (!lastAdministratorRule.IsRemovalAllowed(targetIsFunctionalAdmin, functionalAdminCount))
                return new LastFunctionalAdmin();
        }

        var lockoutResult = await userManager.SetLockoutEndDateAsync(target, UserLockout.DeactivatedUntil);
        if (!lockoutResult.Succeeded)
            return Unexpected("desativar usuário", lockoutResult, actorUserId);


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

        if (actorUserId == targetUserId)
            return new CannotActOnOwnAccount();

        var nowUtc = DateTime.UtcNow;

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var target = await userManager.FindByIdAsync(targetUserId);
        if (target is null)
            return new UserNotFound();

        if (target.LockoutEnd.ToUserStatus(nowUtc) != UserStatus.Deactivated)
            return new NotDeactivated();

        var lockoutResult = await userManager.SetLockoutEndDateAsync(target, null);
        if (!lockoutResult.Succeeded)
            return Unexpected("reativar usuário", lockoutResult, actorUserId);

        var resetResult = await userManager.ResetAccessFailedCountAsync(target);
        if (!resetResult.Succeeded)
            return Unexpected("reativar usuário", resetResult, actorUserId);

        dbContext.AuditEvents.Add(AuditEvent.ForUserReactivated(actorUserId, target.Id, nowUtc));
        await dbContext.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return new UserReactivated();
    }

    public async Task<ChangeRoleOutcome> ChangeRoleAsync(
        string actorUserId, string targetUserId, string newRole, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);
        ArgumentException.ThrowIfNullOrWhiteSpace(targetUserId);

        if (!Roles.Assignable.Contains(newRole))
            return new InvalidRole();

        if (actorUserId == targetUserId)
            return new CannotActOnOwnAccount();

        var nowUtc = DateTime.UtcNow;

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var target = await userManager.FindByIdAsync(targetUserId);
        if (target is null)
            return new UserNotFound();

        var currentRoles = await userManager.GetRolesAsync(target);
        if (currentRoles.Count != 1)
        {
            logger.LogError(
                "Usuário {TargetUserId} com {RoleCount} papéis ao trocar papel (ação de {ActorUserId}); esperado exatamente 1.",
                target.Id, currentRoles.Count, actorUserId);

            return new UnexpectedFailure();
        }

        var oldRole = currentRoles[0];
        if (oldRole == newRole)
            return new RoleUnchanged();

        var targetIsFunctionalAdmin = oldRole == Roles.Admin
                                      && target.LockoutEnd.ToUserStatus(nowUtc) != UserStatus.Deactivated;
        if (targetIsFunctionalAdmin)
        {
            var functionalAdminCount = await CountFunctionalAdminsAsync(nowUtc);

            if (!lastAdministratorRule.IsRemovalAllowed(targetIsFunctionalAdmin, functionalAdminCount))
                return new LastFunctionalAdmin();
        }

        var removeResult = await userManager.RemoveFromRoleAsync(target, oldRole);
        if (!removeResult.Succeeded)
            return Unexpected("trocar papel", removeResult, actorUserId);

        var addResult = await userManager.AddToRoleAsync(target, newRole);
        if (!addResult.Succeeded)
            return Unexpected("trocar papel", addResult, actorUserId);

        var stampResult = await userManager.UpdateSecurityStampAsync(target);
        if (!stampResult.Succeeded)
            return Unexpected("trocar papel", stampResult, actorUserId);

        dbContext.AuditEvents.Add(AuditEvent.ForUserRoleChanged(actorUserId, target.Id, nowUtc, oldRole, newRole));
        await dbContext.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return new UserRoleChanged();
    }

    public async Task<ResetPasswordOutcome> ResetPasswordAsync(
        string actorUserId, string targetUserId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);
        ArgumentException.ThrowIfNullOrWhiteSpace(targetUserId);

        if (actorUserId == targetUserId)
            return new CannotActOnOwnAccount();

        var temporaryPassword = temporaryPasswordGenerator.Generate();
        var nowUtc = DateTime.UtcNow;

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var target = await userManager.FindByIdAsync(targetUserId);
        if (target is null)
            return new UserNotFound();

        // Sem e-mail e sem token providers: tira a senha antiga e define a temporária
        var removeResult = await userManager.RemovePasswordAsync(target);
        if (!removeResult.Succeeded)
            return Unexpected("redefinir senha", removeResult, actorUserId);

        var addResult = await userManager.AddPasswordAsync(target, temporaryPassword);
        if (!addResult.Succeeded)
            return Unexpected("redefinir senha", addResult, actorUserId);

        target.MustChangePassword = true;

        var flagResult = await userManager.UpdateAsync(target);
        if (!flagResult.Succeeded)
            return Unexpected("redefinir senha", flagResult, actorUserId);

        var stampResult = await userManager.UpdateSecurityStampAsync(target);
        if (!stampResult.Succeeded)
            return Unexpected("redefinir senha", stampResult, actorUserId);

        dbContext.AuditEvents.Add(AuditEvent.ForUserPasswordReset(actorUserId, target.Id, nowUtc));
        await dbContext.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return new PasswordReset(target.UserName ?? string.Empty, temporaryPassword);
    }

    public async Task<ChangeOwnPasswordOutcome> ChangeOwnPasswordAsync(
        string userId, string currentPassword, string newPassword)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentException.ThrowIfNullOrEmpty(currentPassword);
        ArgumentException.ThrowIfNullOrEmpty(newPassword);

        // O Identity não proíbe repetir a senha atual. Aqui forçamos a política definida
        if (currentPassword == newPassword)
            return new NewPasswordSameAsCurrent();

        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
            return new UserNotFound();

        var changeResult = await userManager.ChangePasswordAsync(user, currentPassword, newPassword);
        if (!changeResult.Succeeded)
        {
            var codes = changeResult.Errors.Select(e => e.Code).ToList();

            if (codes.Contains(nameof(IdentityErrorDescriber.PasswordMismatch)))
                return new WrongCurrentPassword();

            if (codes.All(IsPasswordPolicyCode))
                return new WeakPassword();

            return Unexpected("alterar a própria senha", changeResult, userId);
        }

        if (user.MustChangePassword)
        {
            user.MustChangePassword = false;

            var flagResult = await userManager.UpdateAsync(user);
            if (!flagResult.Succeeded)
                return Unexpected("alterar a própria senha", flagResult, userId);
        }

        return new PasswordChanged();
    }

    private static bool IsPasswordPolicyCode(string code)
    {
        return code is nameof(IdentityErrorDescriber.PasswordTooShort)
            or nameof(IdentityErrorDescriber.PasswordRequiresNonAlphanumeric)
            or nameof(IdentityErrorDescriber.PasswordRequiresDigit)
            or nameof(IdentityErrorDescriber.PasswordRequiresLower)
            or nameof(IdentityErrorDescriber.PasswordRequiresUpper)
            or nameof(IdentityErrorDescriber.PasswordRequiresUniqueChars);
    }

    private async Task<int> CountFunctionalAdminsAsync(DateTime nowUtc)
    {
        var admins = await userManager.GetUsersInRoleAsync(Roles.Admin);
        return admins.Count(a => a.LockoutEnd.ToUserStatus(nowUtc) != UserStatus.Deactivated);
    }

    private UnexpectedFailure Unexpected(string operation, IdentityResult result, string actorUserId)
    {
        logger.LogError(
            "Falha inesperada ao {Operation} (ação de {ActorUserId}). Códigos: {Codes}",
            operation, actorUserId, string.Join(", ", result.Errors.Select(e => e.Code)));

        return new UnexpectedFailure();
    }
}
