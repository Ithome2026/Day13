using src;

namespace test;

public class ReportExporterTests
{
    [Fact]
    public void CalcSubtotal()
    {
        var capturedSubtotal = 0m;
        var exporter = new ReportExporter((_, subtotal) =>
        {
            capturedSubtotal = subtotal;
            return [];
        });

        exporter.Export(month: 5);

        Assert.Equal(32m, capturedSubtotal);
    }
}