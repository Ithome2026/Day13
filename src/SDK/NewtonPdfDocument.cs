namespace src;

public sealed class NewtonPdfDocument
{
    public void AddTable(IReadOnlyList<ReportRow> rows, decimal subtotal) { }
    public byte[] Render() => Array.Empty<byte>();
}
