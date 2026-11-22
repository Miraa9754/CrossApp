using Core.Domain;
using Core.Reports;

namespace Core.Tests;

public class ReportServiceTests
{
    private static List<Product> CreateProducts() =>
    [
        Product.Create("P1", "SKU-BIG", "Клавіатура", "шт", 50),
        Product.Create("P2", "SKU-MID", "Миша", "шт", 20),
        Product.Create("P3", "SKU-LOW", "Навушники", "шт", 5),
        Product.Create("P4", "SKU-EMPTY", "Флешка", "шт", 0)
    ];

    [Fact]
    public void TopByQuantity_ReturnsProductsInDescendingOrder()
    {
        // Arrange
        var products = CreateProducts();

        // Act
        var result = ReportService.TopByQuantity(products, 2);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("SKU-BIG", result[0].Sku);
        Assert.Equal("SKU-MID", result[1].Sku);
    }

    [Theory]
    [InlineData(10, 2)]
    [InlineData(1, 1)]
    [InlineData(0, 0)]
    public void LowStock_ReturnsProductsBelowThreshold(
        int threshold,
        int expectedCount)
    {
        // Arrange
        var products = CreateProducts();

        // Act
        var result = ReportService.LowStock(products, threshold);

        // Assert
        Assert.Equal(expectedCount, result.Count);
    }

    [Fact]
    public void Totals_ReturnsCorrectStatistics()
    {
        // Arrange
        var products = CreateProducts();

        // Act
        var result = ReportService.Totals(products);

        // Assert
        Assert.Equal(4, result.Items);
        Assert.Equal(75, result.Total);
        Assert.Equal(18.75, result.Average);
        Assert.Equal(50, result.Max);
    }

    [Fact]
    public void Totals_EmptyCollection_ReturnsZeros()
    {
        // Arrange
        var products = new List<Product>();

        // Act
        var result = ReportService.Totals(products);

        // Assert
        Assert.Equal(0, result.Items);
        Assert.Equal(0, result.Total);
        Assert.Equal(0, result.Average);
        Assert.Equal(0, result.Max);
    }
}
