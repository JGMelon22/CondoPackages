using System.ComponentModel.DataAnnotations;
using CondoPackages.Web.Models.Domain.KeyLoans;

namespace CondoPackages.Web.Models.ViewModels.KeyLoans;

public class KeyLoanReportViewModel
{
    public KeyArea? Area { get; set; }
    public KeyLoanStatus? Status { get; set; }

    [Required(ErrorMessage = "Informe a data inicial.")]
    public DateOnly? From { get; set; }

    [Required(ErrorMessage = "Informe a data final.")]
    public DateOnly? To { get; set; }
}
