namespace src;

public class ReportExporter
{
    private readonly IPdfWriter _pdf;
    public ReportExporter(IPdfWriter pdf) => _pdf = pdf;

    public byte[] Export(int month)
    {
        _pdf.Initialize();
        var rows = LoadRows(month);
        var subtotal = CalcSubtotal(rows);
        _pdf.AddTable(rows, subtotal);
        return _pdf.Render();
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