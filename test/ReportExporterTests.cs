using Moq;
using src;

namespace test;

public class ReportExporterTests
{
    [Fact]
    public void CalcSubtotal()
    {
        var pdf = new Mock<IPdfWriter>();
        var exporter = new ReportExporter(pdf.Object);
        exporter.Export(month: 5);

        pdf.Verify(x => x.AddTable(
            It.IsAny<IReadOnlyList<ReportRow>>(),
            32m), Times.Once);
    }
}