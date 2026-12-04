using System.Net;
using System.Net.Http.Json;
using System.Net.Sockets;

namespace RBBH.CollateralAppraisal.Web.Api;

internal sealed class ApiResponseDiagnostics(ILogger<ApiResponseDiagnostics> logger) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        HttpResponseMessage response;
        try
        {
            response = await base.SendAsync(request, cancellationToken);
        }
        catch (HttpRequestException exception) when (
            request.RequestUri?.IsLoopback == true &&
            exception.InnerException is SocketException { SocketErrorCode: SocketError.ConnectionRefused })
        {
            response = new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
            {
                RequestMessage = request,
                Content = JsonContent.Create(new { code = "backend.connection_refused" })
            };
        }

        if (!response.IsSuccessStatusCode && request.RequestUri is { } uri)
            logger.LogWarning("API returned or mapped to HTTP {StatusCode} for {Method} {Host}{Path}",
                (int)response.StatusCode, request.Method, uri.Authority, uri.AbsolutePath);

        return response;
    }
}
