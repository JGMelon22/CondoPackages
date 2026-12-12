namespace CondoPackages.Web.Models.Home;

public record HomeIndexViewModel(int PendingCount, DateTime? OldestPendingReceivedAtUtc);
