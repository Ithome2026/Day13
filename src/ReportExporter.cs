namespace src;

public class ReportExporter
{
    private readonly PdfRenderer _renderer;

    public ReportExporter(PdfRenderer renderer)
        => _renderer = renderer;

    public byte[] Export(int month)
    {
        var rows = LoadRows(month);
        var subtotal = CalcSubtotal(rows);
        return _renderer(rows, subtotal);
    }

    private IReadOnlyList<ReportRow> LoadRows(int month)
        => month == 5
            ? [new ReportRow(Quantity: 1, UnitPrice: 31.1m)]
            : Array.Empty<ReportRow>();

    private static decimal CalcSubtotal(IReadOnlyList<ReportRow> rows)
    {
        decimal sum = 0m;
        foreach (var r in rows)
            sum += r.Quantity * r.UnitPrice;
        return Math.Ceiling(sum);
    }
}

public class Program()
{
    public static void Main()
    {
        var exporter = new ReportExporter(PdfRendering);
        exporter.Export(5);
    }
    
    private static byte[] PdfRendering(IReadOnlyList<ReportRow> rows, decimal subtotal)
    {
        var pdf = new NewtonPdfDocument(); // 第三方套件
        pdf.AddTable(rows, subtotal);
        return pdf.Render();
    }
}
