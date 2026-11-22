using Core.Domain;
using Core.Events;
using Core.Services;
using Core.Storage;

namespace Core.Tests;

public class CatalogServiceTests
{
    [Fact]
    public void Add_ValidProduct_StoresProduct()
    {
        // Arrange
        var store = new InMemoryCatalogStore();
        var service = new CatalogService(store);

        // Act
        var product = service.Add(
            "TEST-01",
            "Тестова клавіатура",
            "шт",
            10);

        // Assert
        Assert.Single(store.List());
        Assert.Equal("TEST-01", product.Sku);
        Assert.Equal(10, product.Quantity);
    }

    [Fact]
    public void Add_ValidProduct_RaisesChangedEventOnce()
    {
        // Arrange
        var store = new InMemoryCatalogStore();
        var service = new CatalogService(store);

        var eventCount = 0;
        CatalogChangedEventArgs? eventArgs = null;

        service.Changed += (_, e) =>
        {
            eventCount++;
            eventArgs = e;
        };

        // Act
        var product = service.Add(
            "TEST-02",
            "Тестова миша",
            "шт",
            5);

        // Assert
        Assert.Equal(1, eventCount);
        Assert.NotNull(eventArgs);
        Assert.Equal(product.Id, eventArgs.Id);
        Assert.Equal(CatalogChangeKind.Added, eventArgs.Kind);
        Assert.Equal(5, eventArgs.Delta);
        Assert.Equal(5, eventArgs.QuantityAfter);
    }

    [Fact]
    public void Add_NegativeQuantity_ThrowsException()
    {
        // Arrange
        var store = new InMemoryCatalogStore();
        var service = new CatalogService(store);

        // Act
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => service.Add(
                "TEST-03",
                "Некоректний товар",
                "шт",
                -5));

        // Assert
        Assert.NotNull(exception);
        Assert.Empty(store.List());
    }
}
