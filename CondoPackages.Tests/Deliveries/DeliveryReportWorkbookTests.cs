using ClosedXML.Excel;
using CondoPackages.Web.Models.Domain.Deliveries;
using CondoPackages.Web.Models.ViewModels.Deliveries;
using CondoPackages.Web.Models.Domain.Common;
using CondoPackages.Web.Services.Deliveries;

namespace CondoPackages.Tests.Deliveries;

[TestFixture]
public class DeliveryReportWorkbookTests
{
    [Test]
    public void Should_KeepTextAsText_When_ValueLooksLikeFormulaOrNumber()
    {
        // Arrange
        var rows = new List<DeliveryReportRow>
        {
            new()
            {
                Apartment = "0101",
                RecipientName = "=1+1",
                Status = DeliveryStatus.Pending,
                ReceivedAtUtc = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc)
             }
        };

        // Act
        var bytes = new DeliveryReportWorkbook().Build(rows);

        // Assert
        using var stream = new MemoryStream(bytes);
        using var workbook = new XLWorkbook(stream);
        var sheet = workbook.Worksheet("Encomendas");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(sheet.Cell("A2").DataType, Is.EqualTo(XLDataType.Text));
            Assert.That(sheet.Cell("A2").GetString(), Is.EqualTo("0101"));
            Assert.That(sheet.Cell("B2").DataType, Is.EqualTo(XLDataType.Text));
            Assert.That(sheet.Cell("B2").HasFormula, Is.False);
            Assert.That(sheet.Cell("B2").GetString(), Is.EqualTo("=1+1"));
        }
    }
}
