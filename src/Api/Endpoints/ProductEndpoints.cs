
using System.Security.Cryptography;
using Api.Contracts;
using Core.Abstractions;
using Core.Domain;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Api.Endpoints;

public static class ProductEndpoints
{
    public static void MapProducts(this WebApplication app)
    {
        var group = app.MapGroup("/api/products").WithTags("Products");

        // GET: отримати всі товари
        group.MapGet("/", (ICatalogStore store) =>
            TypedResults.Ok(store.List().Select(ToApiDto).ToList()));

        // GET: отримати товар за ID
        group.MapGet("/{id}", (string id, ICatalogStore store) =>
        {
            var product = store.GetById(id);

            return product is null
                ? Results.Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Товар не знайдено",
                    detail: $"Товар з ID '{id}' не існує.")
                : Results.Ok(ToApiDto(product));
        });

        // POST: створити товар
        group.MapPost("/", (SaveProductRequest request, ICatalogStore store) =>
        {
            if (!request.TryValidate(out var errors))
                return Results.ValidationProblem(errors);

            var id = Convert.ToHexString(
                RandomNumberGenerator.GetBytes(4)).ToLowerInvariant();

            var product = Product.Create(
                id, request.Sku, request.Name, request.Unit, request.Quantity);

            try
            {
                store.Add(product);
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqliteException
                {
                    SqliteExtendedErrorCode: 2067
                })
            {
                return Results.Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "Конфлікт даних",
                    detail: "Товар з таким артикулом уже існує.");
            }

            return Results.Created(
                $"/api/products/{product.Id}", ToApiDto(product));
        });

        // PUT: оновити товар
        group.MapPut("/{id}", (string id, SaveProductRequest request,
            ICatalogStore store) =>
        {
            if (!request.TryValidate(out var errors))
                return Results.ValidationProblem(errors);

            if (store.GetById(id) is null)
                return Results.Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Товар не знайдено",
                    detail: $"Товар з ID '{id}' не існує.");

            var replacement = Product.Create(
                id, request.Sku, request.Name, request.Unit, request.Quantity);

            store.Update(replacement);

            return Results.Ok(ToApiDto(replacement));
        });

        // DELETE: видалити товар
        group.MapDelete("/{id}", (string id, ICatalogStore store) =>
            store.Remove(id)
                ? Results.NoContent()
                : Results.Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Товар не знайдено",
                    detail: $"Товар з ID '{id}' не існує."));
    }

    private static ProductDto ToApiDto(Product product) =>
        new(product.Id, product.Sku, product.Name,
            product.Unit, product.Quantity);
}
