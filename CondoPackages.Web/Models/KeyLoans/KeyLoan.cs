using System.ComponentModel.DataAnnotations;

namespace CondoPackages.Web.Models.KeyLoans;

public class KeyLoan
{
    private KeyLoan() { }

    public int Id { get; private set; }
    public KeyArea Area { get; private set; }
    public string Apartment { get; private set; } = string.Empty;
    public string ResidentName { get; private set; } = string.Empty;
    public KeyLoanStatus Status { get; private set; }

    public KeyArea? ActiveArea { get; private set; }

    public DateTime PickedUpAtUtc { get; private set; }
    public string PickedUpByUserId { get; private set; } = string.Empty;

    public DateTime? ReturnedAtUtc { get; private set; }
    public string? ReturnedByUserId { get; private set; }

    public DateTime? CancelledAtUtc { get; private set; }
    public string? CancelledByUserId { get; private set; }
    public string? CancellationReason { get; private set; }

    [Timestamp]
    public uint Version { get; private set; }

    public static KeyLoan PickUp(
        KeyArea area, string apartment, string residentName, string userId, DateTime nowUtc)
    {
        return new KeyLoan
        {
            Area = area,
            ActiveArea = area,
            Apartment = apartment,
            ResidentName = residentName,
            Status = KeyLoanStatus.PickedUp,
            PickedUpAtUtc = nowUtc,
            PickedUpByUserId = userId
        };
    }

    public bool TryReturn(string userId, DateTime nowUtc)
    {
        if (Status != KeyLoanStatus.PickedUp)
            return false;

        Status = KeyLoanStatus.Returned;
        ActiveArea = null;
        ReturnedAtUtc = nowUtc;
        ReturnedByUserId = userId;
        return true;
    }

    public bool TryCancel(string reason, string userId, DateTime nowUtc)
    {
        if (Status != KeyLoanStatus.PickedUp)
            return false;

        Status = KeyLoanStatus.Cancelled;
        ActiveArea = null;
        CancelledAtUtc = nowUtc;
        CancelledByUserId = userId;
        CancellationReason = reason;
        return true;
    }
}
