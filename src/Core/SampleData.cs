using Core.Domain;

namespace Core;

public static class SampleData
{
    public static IEnumerable<Product> Products()
    {
        return
        [
            Product.Create("P001", "SKU-001", "Клавіатура Logitech", "шт", 15),
            Product.Create("P002", "SKU-002", "Миша Logitech", "шт", 20),
            Product.Create("P003", "SKU-003", "Монітор Samsung", "шт", 8),
            Product.Create("P004", "SKU-004", "SSD Kingston 1TB", "шт", 12),
            Product.Create("P005", "SKU-005", "Оперативна пам'ять DDR4", "шт", 18),
            Product.Create("P006", "SKU-006", "Процесор Intel Core i5", "шт", 6),
            Product.Create("P007", "SKU-007", "Материнська плата ASUS", "шт", 7),
            Product.Create("P008", "SKU-008", "Відеокарта NVIDIA", "шт", 4),
            Product.Create("P009", "SKU-009", "Блок живлення 650W", "шт", 10),
            Product.Create("P010", "SKU-010", "Корпус комп'ютерний", "шт", 9),
            Product.Create("P011", "SKU-011", "Кабель HDMI", "шт", 30),
            Product.Create("P012", "SKU-012", "Кабель Ethernet", "м", 100),
            Product.Create("P013", "SKU-013", "Флешнакопичувач 64GB", "шт", 25),
            Product.Create("P014", "SKU-014", "Вебкамера Logitech", "шт", 11),
            Product.Create("P015", "SKU-015", "Навушники HyperX", "шт", 13),

            Product.Create("P016", "SKU-016", "Кабель USB", "м", 80),
            Product.Create("P017", "SKU-017", "Термопаста Arctic", "г", 250),
            Product.Create("P018", "SKU-018", "Термопрокладки", "г", 120),
            Product.Create("P019", "SKU-019", "Гвинти для корпусу", "уп", 15),
            Product.Create("P020", "SKU-020", "Стяжки для кабелів", "уп", 5)
        ];
    }
}
