using System.ComponentModel.DataAnnotations;

namespace CondoPackages.Web.Models.Deliveries;

public class ValidApartmentAttribute() :
    ValidationAttribute("Selecione um apartamento da lista.")
{
    public override bool IsValid(object? value)
    {
        return value switch
        {
            null or "" => true,
            string apartment => ApartmentCatalog.Contains(apartment),
            _ => false
        };
    }
}
