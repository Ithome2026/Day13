namespace src;

public static class ReportRowSubtotalCalculator
{
    public static decimal Execute(IReadOnlyList<ReportRow> rows)
    {
        decimal sum = 0m;
        foreach (var r in rows)
            sum += r.Quantity * r.UnitPrice;
        return Math.Ceiling(sum);
    }
}