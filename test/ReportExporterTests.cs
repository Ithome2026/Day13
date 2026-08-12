using src;

namespace test;

public class ReportExporterTests
{
    [Fact]
    public void CalcSubtotal()
    {
        List<ReportRow> rows =
        [
            new (Quantity: 1, UnitPrice: 15.5m),
            new (Quantity: 1, UnitPrice: 14m)
        ];

        Assert.Equal(30m, ReportRowSubtotalCalculator.Execute(rows));
    }
}