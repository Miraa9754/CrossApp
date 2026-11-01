using Core;
using Core.Abstractions;
using Core.Services;
using Core.Storage;

namespace Cli.Demos;

public static class Lab5Demo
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

        Console.WriteLine($"Сховище: {store.GetType().Name}");
        Console.WriteLine();

        Console.WriteLine("=== Додавання товару ===");

        var created = service.Add(
            "SKU-101",
            "Кабель UTP cat6",
            "м",
            50);

        Console.WriteLine($"Додано: {created}");

        Console.WriteLine();
        Console.WriteLine("=== Надходження товару ===");

        service.Receive(created.Id, 25);
        Console.WriteLine($"Після надходження: {service.Find(created.Id)}");

        Console.WriteLine();
        Console.WriteLine("=== Видача товару ===");

        service.Issue(created.Id, 10);
        Console.WriteLine($"Після видачі: {service.Find(created.Id)}");

        Console.WriteLine();
        Console.WriteLine("=== Увесь каталог ===");

        foreach (var product in service.All())
        {
            Console.WriteLine(
                $"{product.Id} | {product.Sku,-10} | {product.Name,-25} | {product.Quantity,5} {product.Unit}");
        }

        Console.WriteLine();
        Console.WriteLine("=== Пошук товару ===");

        var found = service.Find(created.Id);
        Console.WriteLine(found is null ? "Товар не знайдено." : $"Знайдено: {found}");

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
    }
}
