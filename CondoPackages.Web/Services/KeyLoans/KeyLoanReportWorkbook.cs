using ClosedXML.Excel;
using CondoPackages.Web.Models.Domain.Deliveries;
using CondoPackages.Web.Models.ViewModels.Deliveries;
using CondoPackages.Web.Models.Domain.Common;
using CondoPackages.Web.Models.Domain.KeyLoans;
using CondoPackages.Web.Models.ViewModels.KeyLoans;

namespace CondoPackages.Web.Services.KeyLoans;

public class KeyLoanReportWorkbook : IKeyLoanReportWorkbook
{
    private const string SheetName = "Chaves";
    private const string DateTimeFormat = "dd/mm/yyyy hh:mm";

    private static readonly (string Header, double Width)[] Columns =
        [
        ("Chave", 20),
        ("Apartamento", 14),
        ("Status", 12),
        ("Retirada em", 18),
        ("Devolvida em", 18),
        ("Cancelada em", 18)
    ];

    public byte[] Build(IReadOnlyList<KeyLoanReportRow> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);

        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add(SheetName);

        for (var c = 0; c < Columns.Length; c++)
        {
            var header = sheet.Cell(1, c + 1);
            header.Value = Columns[c].Header;
            header.Style.Font.Bold = true;
            sheet.Column(c + 1).Width = Columns[c].Width;
        }

        for (var i = 0; i < rows.Count; i++)
        {
            var row = rows[i];
            var r = i + 2;

            SetText(sheet.Cell(r, 1), row.Area.ToLabel());
            SetText(sheet.Cell(r, 2), row.Apartment);
            SetText(sheet.Cell(r, 3), row.Status.ToLabel());
            SetLocalDate(sheet.Cell(r, 4), row.PickedUpAtUtc);
            SetLocalDate(sheet.Cell(r, 5), row.ReturnedAtUtc);
            SetLocalDate(sheet.Cell(r, 6), row.CancelledAtUtc);
        }

        sheet.SheetView.FreezeRows(1);
        sheet.Range(1, 1, rows.Count + 1, Columns.Length).SetAutoFilter();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private static void SetText(IXLCell cell, string? text)
    {
        if (text is not null)
            cell.Value = text;
    }

    private static void SetLocalDate(IXLCell cell, DateTime? utc)
    {
        if (utc is not { } value)
            return;

        cell.Value = CondominiumTime.ToLocal(value);
        cell.Style.DateFormat.Format = DateTimeFormat;
    }
}
