using Core.Abstractions;
using System;
using Core.Domain;
using Core.Events;

namespace Core.Services;

public sealed class CatalogService(ICatalogStore store)
{
    private readonly ICatalogStore _store =
        store ?? throw new ArgumentNullException(nameof(store));

    public event EventHandler<CatalogChangedEventArgs>? Changed;

    private void OnChanged(Product product, CatalogChangeKind kind, int delta) =>
        Changed?.Invoke(this,
            new CatalogChangedEventArgs(product.Id, kind, delta, product.Quantity));

    public Product Add(string sku, string name, string unit, int quantity)
    {
        var product = Product.Create(
            Guid.NewGuid().ToString("N")[..8],
            sku,
            name,
            unit,
            quantity);

        _store.Add(product);
        OnChanged(product, CatalogChangeKind.Added, quantity);
        return product;
    }

    public void Receive(string id, int quantity)
    {
        var product = _store.GetById(id)
            ?? throw new InvalidOperationException($"Немає запису з id={id}.");

        product.RegisterArrival(quantity);
        _store.Update(product);
        OnChanged(product, CatalogChangeKind.Received, quantity);
    }

    public void Issue(string id, int quantity)
    {
        var product = _store.GetById(id)
            ?? throw new InvalidOperationException($"Немає запису з id={id}.");

        product.Issue(quantity);
        _store.Update(product);
        OnChanged(product, CatalogChangeKind.Issued, -quantity);
    }

    public IReadOnlyList<Product> All() => _store.List();

    public Product? Find(string id) => _store.GetById(id);

    public IReadOnlyList<Product> FindAll(Func<Product, bool> predicate) =>
        _store.List().Where(predicate).ToList();

    public void Remove(string id)
    {
        var product = _store.GetById(id)
            ?? throw new InvalidOperationException($"Немає запису з id={id}.");

        if (!_store.Remove(id))
            throw new InvalidOperationException($"Не вдалося видалити запис з id={id}.");

        OnChanged(product, CatalogChangeKind.Removed, -product.Quantity);
    }

    public async Task<int> ImportAsync(
        ICatalogImporter importer,
        string path,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(importer);

        var products = await importer.LoadAsync(path, ct);
        var added = 0;

        foreach (var product in products)
        {
            ct.ThrowIfCancellationRequested();

            if (_store.GetById(product.Id) is not null)
                continue;

            _store.Add(product);
            OnChanged(product, CatalogChangeKind.Added, product.Quantity);
            added++;
        }

        return added;
    }
}
