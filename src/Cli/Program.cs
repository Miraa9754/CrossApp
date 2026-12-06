using System.Reflection;
using Core.Configuration;
using Core.Services;
using Core.Storage;
using Microsoft.Extensions.Configuration;

var environment = Environment.GetEnvironmentVariable("CROSSAPP_ENVIRONMENT")
                  ?? "Development";

var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .AddJsonFile($"appsettings.{environment}.json", optional: true)
    .AddUserSecrets(Assembly.GetExecutingAssembly(), optional: true)
    .AddEnvironmentVariables(prefix: "CROSSAPP_")
    .AddCommandLine(args)
    .Build();

var options = config.Get<AppOptions>() ?? new AppOptions();

var legacyDataPath = Environment.GetEnvironmentVariable("CROSSAPP_DATA_PATH");

var storage = new StorageOptions
{
    DataPath = string.IsNullOrWhiteSpace(legacyDataPath)
        ? options.Storage.DataPath
        : legacyDataPath,
    FileName = options.Storage.FileName
};

var fullPath = storage.ResolveFullPath(AppContext.BaseDirectory);
var store = new FileCatalogStore(fullPath);
var catalog = new CatalogService(store);
var products = catalog.All();
if (products.Count == 0)
{
    catalog.Add("SKU-901", "Тестовий товар", "шт.", 25);
}
products = catalog.All();
var apiKey = config["Integration:ApiKey"];

Console.WriteLine("=== CrossApp ===");
Console.WriteLine($"Середовище: {options.EnvironmentName}");
Console.WriteLine($"Рівень логування: {options.Logging.MinimumLevel}");
Console.WriteLine($"Файл даних: {fullPath}");
Console.WriteLine(
    apiKey is null
        ? "ApiKey: не заданий"
        : $"ApiKey: присутній, довжина {apiKey.Length}");
Console.WriteLine($"Сховище: {store.GetType().Name}");
Console.WriteLine($"Кількість товарів у каталозі: {products.Count}");
