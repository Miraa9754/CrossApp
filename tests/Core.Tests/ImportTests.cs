using Core;
using Core.Storage;
using Core.Services;

namespace Core.Tests;

public class ImportTests
{
    [Fact]
    public async Task LoadAsync_ValidJson_ReturnsProducts()
    {
        // Arrange
        var path = Path.GetTempFileName();

        try
        {
            await File.WriteAllTextAsync(path, """
            [
                {
                    "Id": "P001",
                    "Sku": "TEST-01",
                    "Name": "Тестова клавіатура",
                    "Unit": "шт",
                    "Quantity": 10
                }
            ]
            """);

            var importer = new JsonCatalogImporter();

            // Act
            var result = await importer.LoadAsync(path);

            // Assert
            Assert.Single(result);
            Assert.Equal("P001", result[0].Id);
            Assert.Equal("TEST-01", result[0].Sku);
            Assert.Equal(10, result[0].Quantity);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task LoadAsync_InvalidProduct_ThrowsDomainException()
    {
        // Arrange
        var path = Path.GetTempFileName();

        try
        {
            await File.WriteAllTextAsync(path, """
            [
                {
                    "Id": "P002",
                    "Sku": "",
                    "Name": "Некоректний товар",
                    "Unit": "шт",
                    "Quantity": 10
                }
            ]
            """);

            var importer = new JsonCatalogImporter();

            // Act
            var exception = await Assert.ThrowsAsync<DomainException>(
                () => importer.LoadAsync(path));

            // Assert
            Assert.Contains("записі 1", exception.Message);
            Assert.IsType<ArgumentException>(exception.InnerException);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task LoadAsync_CancelledToken_ThrowsOperationCanceledException()
    {
        // Arrange
        var path = Path.GetTempFileName();

        try
        {
            await File.WriteAllTextAsync(path, "[]");

            var importer = new JsonCatalogImporter();
            using var cts = new CancellationTokenSource();

            cts.Cancel();

            // Act & Assert
            await Assert.ThrowsAnyAsync<OperationCanceledException>(
                () => importer.LoadAsync(path, cts.Token));
        }
        finally
        {
            File.Delete(path);
        }
    }
}
