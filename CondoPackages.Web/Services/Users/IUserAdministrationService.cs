using CondoPackages.Web.Services.Users.Results;
using CondoPackages.Web.Models.ViewModels.Users;

namespace CondoPackages.Web.Services.Users;

public interface IUserAdministrationService
{
    Task<List<UserListItem>> ListAsync(CancellationToken cancellationToken = default);

    Task<UserActionTargetOutcome> GetActionTargetAsync(
        string actorUserId, string targetUserId, CancellationToken cancellationToken = default);

    Task<UserActionTarget?> GetTargetSummaryAsync(
        string targetUserId, CancellationToken cancellationToken = default);

    Task<CreateUserOutcome> CreateAsync(
        string actorUserId, string userName, string role, CancellationToken cancellationToken = default);

    Task<DeactivateUserOutcome> DeactivateAsync(
        string actorUserId, string targetUserId, CancellationToken cancellationToken = default);

    Task<ReactivateUserOutcome> ReactivateAsync(
        string actorUserId, string targetUserId, CancellationToken cancellationToken = default);

    Task<ChangeRoleOutcome> ChangeRoleAsync(
        string actorUserId, string targetUserId, string newRole, CancellationToken cancellationToken = default);

    Task<ResetPasswordOutcome> ResetPasswordAsync(
        string actorUserId, string targetUserId, CancellationToken cancellationToken = default);

    Task<ChangeOwnPasswordOutcome> ChangeOwnPasswordAsync(
        string userId, string currentPassword, string newPassword);
}
