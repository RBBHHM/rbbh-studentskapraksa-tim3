using RBBH.CollateralAppraisal.Web.Security;
using RBI.ApiCore;
using RBI.Authentication;

namespace RBBH.CollateralAppraisal.Web.Api;

public static class AppApi
{
    public static void AddAppApi(this IServiceCollection services, IConfiguration configuration,
        IHostEnvironment environment, IdentityConfiguration identity)
    {
        services.AddScoped<ActiveRole>();
        if (!identity.Enabled)
            return;

        var value = configuration["Apis:BaseUrl"];
        if (!Uri.TryCreate(value, UriKind.Absolute, out var baseUrl) ||
            (baseUrl.Scheme != Uri.UriSchemeHttps &&
                (!environment.IsDevelopment() || baseUrl.Scheme != Uri.UriSchemeHttp)) ||
            baseUrl.UserInfo.Length != 0 || baseUrl.Query.Length != 0 || baseUrl.Fragment.Length != 0)
        {
            throw new InvalidOperationException("Configure Apis:BaseUrl with the API service or gateway URL.");
        }

        var configuredPrefix = configuration["Apis:RoutePrefix"];
        var prefix = (configuredPrefix ?? "api").Trim('/');
        if (prefix.Length != 0 && prefix.Split('/').Any(segment =>
            segment.Length == 0 || segment.Any(character =>
                !char.IsAsciiLetterOrDigit(character) && character is not ('-' or '_'))))
            throw new InvalidOperationException("Apis:RoutePrefix must be empty or contain only URL path segments.");

        var serviceRoot = configuredPrefix is null
            ? NormalizeServiceRoot(baseUrl)
            : new UriBuilder(baseUrl) { Path = baseUrl.AbsolutePath.TrimEnd('/') + "/" }.Uri;
        services.AddSingleton(new ApiRouting(serviceRoot, prefix.Length == 0 ? "" : prefix + "/"));
        services.AddTransient<ApplicationCultureHandler>();
        services.AddTransient<ApiResponseDiagnostics>();
        services.AddTransient<ActiveRole.HeaderHandler>();
        services.AddRbiApiClient<ICollateralApi, CollateralApi>("CollateralAppraisal", options =>
        {
            options.BaseUrl = serviceRoot;
            options.Timeout = TimeSpan.FromSeconds(30);
        })
        .AddHttpMessageHandler<ApplicationCultureHandler>()
        .AddHttpMessageHandler<ApiResponseDiagnostics>()
        .AddHttpMessageHandler<ActiveRole.HeaderHandler>()
        .AddRbiUserAccessToken();
    }

    internal static Uri NormalizeServiceRoot(Uri configuredUrl)
    {
        var path = configuredUrl.AbsolutePath.TrimEnd('/');
        // Clients describe routes relative to the API service, including their api/ prefix.
        if (path.EndsWith("/api", StringComparison.OrdinalIgnoreCase))
            path = path[..^4];

        return new UriBuilder(configuredUrl) { Path = path + "/" }.Uri;
    }
}
