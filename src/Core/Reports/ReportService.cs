using Core.Domain;

namespace Core.Reports;

public static class ReportService
{
    // Товари з найбільшою кількістю на складі
    public static IReadOnlyList<StockLine> TopByQuantity(
        IEnumerable<Product> source,
        int n)
    {
        return source
            .OrderByDescending(p => p.Quantity)
            .ThenBy(p => p.Sku, StringComparer.Ordinal)
            .Take(n)
            .Select(p => new StockLine(
                p.Sku,
                p.Name,
                p.Quantity,
                p.Unit))
            .ToList();
    }

    // Товари, кількість яких нижча за встановлений поріг
    public static IReadOnlyList<StockLine> LowStock(
        IEnumerable<Product> source,
        int threshold)
    {
        return source
            .Where(p => p.Quantity < threshold)
            .OrderBy(p => p.Quantity)
            .ThenBy(p => p.Sku, StringComparer.Ordinal)
            .Select(p => new StockLine(
                p.Sku,
                p.Name,
                p.Quantity,
                p.Unit))
            .ToList();
    }

    // Групування товарів за одиницями вимірювання
    public static IReadOnlyList<GroupSummary> ByUnit(
        IEnumerable<Product> source)
    {
        return source
            .GroupBy(p => p.Unit, StringComparer.OrdinalIgnoreCase)
            .Select(g => new GroupSummary(
                g.Key,
                g.Count(),
                g.Sum(p => p.Quantity)))
            .OrderByDescending(g => g.TotalQuantity)
            .ThenBy(g => g.Key, StringComparer.Ordinal)
            .ToList();
    }

    // Загальна статистика складу
    public static (int Items, int Total, double Average, int Max) Totals(
        IEnumerable<Product> source)
    {
        var products = source.ToList();

        if (products.Count == 0)
        {
            return (0, 0, 0d, 0);
        }

        return (
            products.Count,
            products.Sum(p => p.Quantity),
            products.Average(p => p.Quantity),
            products.Max(p => p.Quantity)
        );
    }
}
