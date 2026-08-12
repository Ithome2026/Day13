namespace src;

public sealed class NewtonPdfDocumentWriter : IPdfWriter
{
    private NewtonPdfDocument _doc = new();

    public void Initialize()
        => _doc = new NewtonPdfDocument();
    
    public void AddTable(IReadOnlyList<ReportRow> rows, decimal subtotal)
        => _doc.AddTable(rows, subtotal);

    public byte[] Render() => _doc.Render();
}