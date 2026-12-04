namespace RBBH.CollateralAppraisal.Web.Api;

internal sealed class ApiResponseDiagnostics(ILogger<ApiResponseDiagnostics> logger) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var response = await base.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode && request.RequestUri is { } uri)
            logger.LogWarning("API returned HTTP {StatusCode} for {Method} {Host}{Path}",
                (int)response.StatusCode, request.Method, uri.Authority, uri.AbsolutePath);

        return response;
    }
}
