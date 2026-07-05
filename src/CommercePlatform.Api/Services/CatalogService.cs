namespace Catalogservice.Services;

public class CatalogserviceService
{
    public Task<object> ExecuteAsync(CancellationToken ct = default)
        => Task.FromResult<object>(new { Module = "catalogservice" });
}
