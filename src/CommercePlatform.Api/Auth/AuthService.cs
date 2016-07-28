namespace Auth.Services;

public class AuthService
{
    public Task<object> ExecuteAsync(CancellationToken ct = default)
        => Task.FromResult<object>(new { Module = "auth" });
}
