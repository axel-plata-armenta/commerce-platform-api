namespace Orders.Services;

public class OrdersService
{
    public Task<object> ExecuteAsync(CancellationToken ct = default)
        => Task.FromResult<object>(new { Module = "orders" });
}

namespace Orders.Services;

public class OrdersService
{
    public Task<object> ExecuteAsync(CancellationToken ct = default)
        => Task.FromResult<object>(new { Module = "orders" });
}
