using Core.Domain;
using Core;
using Core.Abstractions;
using Core.Reports;
using Core.Services;
using Core.Storage;

namespace Cli.Demos;

public static class Lab7Demo
{
    public static void Run(bool useFile)
    {
        string dataPath = Path.Combine(
            AppContext.BaseDirectory,
            "data",
            "catalog.json");

        ICatalogStore store = useFile
            ? new FileCatalogStore(dataPath)
            : new InMemoryCatalogStore(SampleData.Products());

        var service = new CatalogService(store);

        var products = service.All();

        Console.WriteLine("========================================");
        Console.WriteLine(" ЛАБОРАТОРНА РОБОТА №7");
        Console.WriteLine(" ЗВІТИ ЗА ДОПОМОГОЮ LINQ");
        Console.WriteLine("========================================");
        Console.WriteLine($"Сховище: {store.GetType().Name}");
        Console.WriteLine($"Кількість товарних позицій: {products.Count}");
        Console.WriteLine();

        Console.WriteLine("=== 1. ТОП-5 ТОВАРІВ ЗА КІЛЬКІСТЮ ===");

        var top = ReportService.TopByQuantity(products, 5);
        PrintStockLines(top);

        Console.WriteLine();
        Console.WriteLine("=== 2. ТОВАРИ З НИЗЬКИМ ЗАПАСОМ (МЕНШЕ 10) ===");

        var lowStock = ReportService.LowStock(products, 10);
        PrintStockLines(lowStock);

        Console.WriteLine();
        Console.WriteLine("=== 3. ГРУПУВАННЯ ЗА ОДИНИЦЯМИ ВИМІРЮВАННЯ ===");

        var groups = ReportService.ByUnit(products);

        foreach (var group in groups)
        {
            Console.WriteLine(
                $"{group.Key,-6} | позицій: {group.Count,3} | загальна кількість: {group.TotalQuantity,5}");
        }

        Console.WriteLine();
        Console.WriteLine("=== 4. ЗАГАЛЬНА СТАТИСТИКА СКЛАДУ ===");

        var totals = ReportService.Totals(products);

        Console.WriteLine($"Кількість позицій:       {totals.Items}");
        Console.WriteLine($"Загальна кількість:      {totals.Total}");
        Console.WriteLine($"Середня кількість:       {totals.Average:F2}");
        Console.WriteLine($"Максимальна кількість:   {totals.Max}");

        Console.WriteLine();
        Console.WriteLine("=== 5. ВІДКЛАДЕНЕ ВИКОНАННЯ LINQ ===");

        var source = products.ToList();

        var query = source.Where(p => p.Quantity < 10);

        Console.WriteLine(
            $"Дефіцитних товарів до зміни джерела: {query.Count()}");

        source.Add(Product.Create(
            "P999",
            "SKU-999",
            "Тестовий товар",
            "шт",
            3));

        Console.WriteLine(
            $"Дефіцитних товарів після зміни джерела: {query.Count()}");

        var snapshot = query.ToList();

        source.Clear();

        Console.WriteLine(
            $"Товарів у створеному знімку після очищення джерела: {snapshot.Count}");

        Console.WriteLine();
        Console.WriteLine("Демонстрацію лабораторної роботи №7 завершено.");
    }

    private static void PrintStockLines(
        IReadOnlyList<StockLine> lines)
    {
        if (lines.Count == 0)
        {
            Console.WriteLine("Товарів не знайдено.");
            return;
        }

        foreach (var line in lines)
        {
            Console.WriteLine(
                $"{line.Sku,-10} {line.Name,-28} {line.Quantity,5} {line.Unit}");
        }
    }
}
