using System.Reflection;
using src;

namespace test;

public class ReportExporterTests
{
    [Fact]
    public void CalcSubtotal()
    {
        var method = typeof(ReportExporter).GetMethod(
            "CalcSubtotal",
            BindingFlags.NonPublic | BindingFlags.Static);

        Assert.NotNull(method);

        IReadOnlyList<ReportRow> rows =
        [
            new(Quantity: 1, UnitPrice: 14m),
            new(Quantity: 1, UnitPrice: 15.5m)
        ];

        var result = method!.Invoke(null, [rows]);

        Assert.Equal(30m, Assert.IsType<decimal>(result));
    }
}