using Core.Domain;

namespace Cli.Demos;

public static class Lab4Demo
{
    public static void Run()
    {
        Console.WriteLine("=== Сценарій 1: успіх ===");

        Product product = Product.Create(
            "P-001",
            "TECH-KB01",
            "Клавіатура Logitech K120",
            "шт",
            25);

        Console.WriteLine(product);

        product.RegisterArrival(10);
        Console.WriteLine("Після надходження:");
        Console.WriteLine(product);

        product.Issue(5);
        Console.WriteLine("Після видачі:");
        Console.WriteLine(product);

        Console.WriteLine();
        Console.WriteLine("=== Сценарій 2: порушення інваріантів ===");

        TryDo("видача більша за залишок", () => product.Issue(1000));
        TryDo("порожній SKU", () =>
            Product.Create("P-002", " ", "Миша HP", "шт", 10));
        TryDo("від'ємний залишок", () =>
            Product.Create("P-003", "TECH-USB03", "Флешка", "шт", -5));
        TryDo("нульова кількість видачі", () => product.Issue(0));

        Console.WriteLine();
        Console.WriteLine("=== Перевірка DTO ===");

        var dto = product.ToDto();
        Product restoredProduct = Product.FromDto(dto);

        Console.WriteLine($"Відновлений товар: {restoredProduct}");
    }

    private static void TryDo(string title, Action action)
    {
        try
        {
            action();
            Console.WriteLine($" {title}: помилка не виникла!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" {title}: {ex.GetType().Name} — {ex.Message}");
        }
    }
}
