namespace Catalog.Services;

public class CatalogService
{
    public Task<object> ExecuteAsync(CancellationToken ct = default)
        => Task.FromResult<object>(new { Module = "catalog" });
}
