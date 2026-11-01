using Core;
using Core.Abstractions;
using Core.Events;
using Core.Services;
using Core.Storage;

namespace Cli.Demos;

public static class Lab6Demo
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

        string logPath = Path.Combine(
            AppContext.BaseDirectory,
            "logs",
            "app.log");

        Directory.CreateDirectory(Path.GetDirectoryName(logPath)!);

        void OnCatalogChanged(object? sender, CatalogChangedEventArgs e)
        {
            var line =
                $"{e.At:HH:mm:ss} {e.Kind,-8} {e.Id} {e.Delta,4:+0;-0} → залишок {e.QuantityAfter}";

            Console.WriteLine(line);
            File.AppendAllText(logPath, line + Environment.NewLine);
        }

        service.Changed += OnCatalogChanged;

        int changes = 0;
        service.Changed += (_, _) => changes++;

        Console.WriteLine($"Сховище: {store.GetType().Name}");
        Console.WriteLine($"Файл журналу: {logPath}");
        Console.WriteLine();

        Console.WriteLine("=== Додавання товару ===");

        var created = service.Add(
            "SKU-101",
            "Кабель UTP cat6",
            "м",
            50);

        Console.WriteLine();
        Console.WriteLine("=== Надходження товару ===");

        service.Receive(created.Id, 25);

        Console.WriteLine();
        Console.WriteLine("=== Видача товару ===");

        service.Issue(created.Id, 10);

        Console.WriteLine();
        Console.WriteLine("=== Видалення тестового товару ===");

        var temporary = service.Add(
            "SKU-TEMP",
            "Тестовий товар",
            "шт",
            3);

        service.Remove(temporary.Id);

        Console.WriteLine();
        Console.WriteLine($"Подій отримано: {changes}");

        Console.WriteLine();
        Console.WriteLine("=== Відписка першого підписника ===");

        service.Changed -= OnCatalogChanged;

        service.Receive(created.Id, 5);

        Console.WriteLine($"Подій отримано: {changes}");
        Console.WriteLine("Операція виконана, але перший підписник уже не отримує повідомлення.");

        Console.WriteLine();
        Console.WriteLine("=== Перевірка помилки ===");

        try
        {
            service.Receive("UNKNOWN", 5);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }

        Console.WriteLine($"Подій після помилки: {changes}");

        Console.WriteLine();
        Console.WriteLine("=== Пошук товарів із залишком менше 10 ===");

        var lowStock = service.FindAll(p => p.Quantity < 10);

        foreach (var product in lowStock)
        {
            Console.WriteLine(product);
        }

        Console.WriteLine();
        Console.WriteLine($"Журнал подій збережено: {logPath}");
    }
}
