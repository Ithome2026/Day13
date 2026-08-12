namespace src;

public interface IPdfWriter
{
    void Initialize();
    void AddTable(IReadOnlyList<ReportRow> rows, decimal subtotal);
    byte[] Render();
}