using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Web.Contracts;

namespace Web.Services;

public sealed class ProductsApiClient(HttpClient http)
{
    public async Task<List<ProductModel>> GetAllAsync()
    {
        return await http.GetFromJsonAsync<List<ProductModel>>("api/products/")
            ?? [];
    }

    public async Task<ProductModel?> GetByIdAsync(string id)
    {
        return await http.GetFromJsonAsync<ProductModel>(
            $"api/products/{Uri.EscapeDataString(id)}");
    }

    public async Task<ApiResult> CreateAsync(ProductModel product)
    {
        var response = await http.PostAsJsonAsync("api/products/", product);
        return await ReadResultAsync(response);
    }

    public async Task<ApiResult> UpdateAsync(string id, ProductModel product)
    {
        var response = await http.PutAsJsonAsync(
            $"api/products/{Uri.EscapeDataString(id)}", product);

        return await ReadResultAsync(response);
    }

    public async Task<ApiResult> DeleteAsync(string id)
    {
        var response = await http.DeleteAsync(
            $"api/products/{Uri.EscapeDataString(id)}");

        return await ReadResultAsync(response);
    }

    private static async Task<ApiResult> ReadResultAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
            return new ApiResult { Success = true };

        var result = new ApiResult
        {
            Success = false,
            Message = response.StatusCode switch
            {
                HttpStatusCode.NotFound => "Товар не знайдено.",
                HttpStatusCode.Conflict => "Товар з таким артикулом уже існує.",
                _ => $"Помилка API: {(int)response.StatusCode}."
            }
        };

        try
        {
            var content = await response.Content.ReadAsStringAsync();

            using var document = JsonDocument.Parse(content);
            var root = document.RootElement;

            if (root.TryGetProperty("errors", out var errors))
            {
                result.Errors = JsonSerializer.Deserialize<Dictionary<string, string[]>>(
                    errors.GetRawText()) ?? [];
            }

            if (root.TryGetProperty("message", out var message))
                result.Message = message.GetString() ?? result.Message;
        }
        catch (JsonException)
        {
            // Залишаємо стандартне повідомлення про помилку.
        }

        return result;
    }
}
