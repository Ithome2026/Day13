namespace src;

public class ReportExporter
{
    public byte[] Export(int month)
    {
        var pdf = new NewtonPdfDocument(); // 第三方套件
        var rows = LoadRows(month);
        var subtotal = CalcSubtotal(rows);
        pdf.AddTable(rows, subtotal);
        return pdf.Render();
    }

    private IReadOnlyList<ReportRow> LoadRows(int month)
        => month == 5
            ? [new ReportRow(Quantity: 1, UnitPrice: 31.5m)]
            : Array.Empty<ReportRow>();

    private static decimal CalcSubtotal(IReadOnlyList<ReportRow> rows)
    {
        decimal sum = 0m;
        foreach (var r in rows)
            sum += r.Quantity * r.UnitPrice;
        return Math.Ceiling(sum);
    }
}