namespace src;

public delegate byte[] PdfRenderer(
    IReadOnlyList<ReportRow> rows,
    decimal subtotal);