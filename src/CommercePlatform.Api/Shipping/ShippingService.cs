namespace Shipping.Services;

public class ShippingService
{
    public Task<object> ExecuteAsync(CancellationToken ct = default)
        => Task.FromResult<object>(new { Module = "shipping" });
}
