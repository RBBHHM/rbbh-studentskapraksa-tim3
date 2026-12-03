namespace RBBH.CollateralAppraisal.Web.Api;

public sealed class ActiveRole
{
    private static readonly AsyncLocal<string?> RequestRole = new();

    public string? Value { get; private set; }

    public Task<T> SendAsync<T>(Func<Task<T>> send) => SendWithRoleAsync(Value, send);

    public async Task<bool> SelectAsync(string role, ICollateralApi api)
    {
        var result = await api.WriteAsync(HttpMethod.Post, "api/me/active-role",
            new { roleCode = role }, CancellationToken.None);
        if (result.IsSuccess) Value = role;
        return result.IsSuccess;
    }

    private static async Task<T> SendWithRoleAsync<T>(string? role, Func<Task<T>> send)
    {
        var previous = RequestRole.Value;
        RequestRole.Value = role;
        try { return await send(); }
        finally { RequestRole.Value = previous; }
    }

    internal sealed class HeaderHandler : DelegatingHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (RequestRole.Value is { } role) request.Headers.Add("X-Active-Role", role);
            return base.SendAsync(request, cancellationToken);
        }
    }
}
