using System.Text.Json;
using Api.Endpoints;
using Core.Abstractions;
using Infrastructure;
using Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
});
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<Api.DomainExceptionHandler>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("WebPolicy", policy =>
    {
        var webOrigin = builder.Configuration["Cors:WebOrigin"]
            ?? "http://localhost:5090";

        policy.WithOrigins(webOrigin)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Отримуємо рядок підключення з конфігурації
var raw = builder.Configuration.GetConnectionString("AppDb")
          ?? "Data Source=data/app.db";

var csb = new SqliteConnectionStringBuilder(raw);

// Формуємо абсолютний шлях до бази даних
if (!Path.IsPathRooted(csb.DataSource))
{
    var full = Path.Combine(
        builder.Environment.ContentRootPath,
        csb.DataSource);

    Directory.CreateDirectory(Path.GetDirectoryName(full)!);
    csb.DataSource = full;
}

// Реєструємо SQLite та сховище через DI
builder.Services.AddDbContext<AppDbContext>(
    options => options.UseSqlite(csb.ConnectionString));

builder.Services.AddScoped<ICatalogStore, EfCatalogStore>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseCors("WebPolicy");

// Застосовуємо міграції в Development
using (var scope = app.Services.CreateScope())
{
    if (app.Environment.IsDevelopment())
    {
        scope.ServiceProvider
            .GetRequiredService<AppDbContext>()
            .Database.Migrate();
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapProducts();

app.Run();
