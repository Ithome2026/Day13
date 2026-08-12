namespace src;

public class ReportExporter
{
    public byte[] Export(int month)
    {
        var pdf = new NewtonPdfDocument(); // 第三方套件
        var rows = LoadRows(month);
        var subtotal = ReportRowSubtotalCalculator.Execute(rows);
        pdf.AddTable(rows, subtotal);
        return pdf.Render();
    }

    private IReadOnlyList<ReportRow> LoadRows(int month)
        => month == 5
            ? [new ReportRow(Quantity: 1, UnitPrice: 32m)]
            : Array.Empty<ReportRow>();
}