namespace CondoPackages.Web.Models.Deliveries;

public class ApartmentCatalog
{
    public const string PentHouse = "Cobertura";

    public static IReadOnlyList<string> All { get; } = Build().AsReadOnly();

    public static bool Contains(string? apartment)
        => apartment is not null && All.Contains(apartment);

    private static List<string> Build()
    {
        List<string> apartments = [];

        for (int floor = 2; floor <= 15; floor++)
        {
            for (int unit = 1; unit <= 6; unit++)
            {
                apartments.Add($"{floor}{unit:00}");
            }
        }

        apartments.Add(PentHouse);
        return apartments;
    }
}