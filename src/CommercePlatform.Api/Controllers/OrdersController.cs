namespace Orderscontroller.Services;

public class OrderscontrollerService
{
    public Task<object> ExecuteAsync(CancellationToken ct = default)
        => Task.FromResult<object>(new { Module = "orderscontroller" });
}
