namespace CondoPackages.Web.Models.Audit;

public class AuditListFilter
{
    public AuditAction? ActionType { get; set; }
    public DateOnly? From { get; set; }
    public DateOnly? To { get; set; }
    public int Page { get; set; }
}