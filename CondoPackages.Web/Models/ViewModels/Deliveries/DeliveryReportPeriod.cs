namespace CondoPackages.Web.Models.ViewModels.Deliveries;

public static class DeliveryReportPeriod
{
    public const int MaxDays = 366;

    public static bool IsValid(DateOnly periodFrom, DateOnly periodTo)
    {
        if (periodFrom > periodTo)
            return false;

        var days = periodTo.DayNumber - periodFrom.DayNumber + 1;
        return days <= MaxDays;
    }
}
