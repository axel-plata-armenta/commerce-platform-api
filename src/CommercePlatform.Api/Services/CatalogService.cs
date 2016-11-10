namespace Catalogservice.Services;

public class CatalogserviceService
{
    public Task<object> ExecuteAsync(CancellationToken ct = default)
        => Task.FromResult<object>(new { Module = "catalogservice" });
}

namespace Catalog.Services;

public class CatalogService
{
    public Task<object> ExecuteAsync(CancellationToken ct = default)
        => Task.FromResult<object>(new { Module = "catalog" });
}

namespace Shipping.Services;

public class ShippingService
{
    public Task<object> ExecuteAsync(CancellationToken ct = default)
        => Task.FromResult<object>(new { Module = "shipping" });
}
