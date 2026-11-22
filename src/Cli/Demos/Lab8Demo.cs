using Core;
using Core.Abstractions;
using Core.Services;
using Core.Storage;

namespace Cli.Demos;

public static class Lab8Demo
{
    public static async Task RunAsync()
    {
        string dataPath = Path.Combine(
            AppContext.BaseDirectory,
            "data",
            "sample-import.json");

        ICatalogStore store = new InMemoryCatalogStore();
        var service = new CatalogService(store);
        var importer = new JsonCatalogImporter();

        using var cts = new CancellationTokenSource();

        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            cts.Cancel();
        };

        service.Changed += (_, e) =>
        {
            Console.WriteLine(
                $"Подія: {e.Kind}, ID: {e.Id}, кількість: {e.QuantityAfter}");
        };

        Console.WriteLine("========================================");
        Console.WriteLine(" ЛАБОРАТОРНА РОБОТА №8");
        Console.WriteLine(" АСИНХРОННИЙ ІМПОРТ ТА СКАСУВАННЯ");
        Console.WriteLine("========================================");
        Console.WriteLine($"Файл імпорту: {dataPath}");
        Console.WriteLine("Для скасування натисніть Ctrl+C.");
        Console.WriteLine();

        try
        {
            int added = await service.ImportAsync(
                importer,
                dataPath,
                cts.Token);

            Console.WriteLine();
            Console.WriteLine($"Імпорт завершено. Додано товарів: {added}");

            foreach (var product in service.All())
                Console.WriteLine(product);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine();
            Console.WriteLine("Імпорт скасовано користувачем.");
        }
        catch (DomainException ex)
        {
            Console.WriteLine($"Помилка даних: {ex.Message}");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"Файл не знайдено: {dataPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Технічна помилка: {ex.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("Демонстрацію лабораторної роботи №8 завершено.");
    }
}
