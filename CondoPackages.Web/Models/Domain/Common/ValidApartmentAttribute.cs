using System.ComponentModel.DataAnnotations;
using CondoPackages.Web.Models.Domain.Deliveries;

namespace CondoPackages.Web.Models.Domain.Common;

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
