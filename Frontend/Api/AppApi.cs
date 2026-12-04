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
            baseUrl.UserInfo.Length != 0 || baseUrl.Query.Length != 0 || baseUrl.Fragment.Length != 0 ||
            !baseUrl.AbsolutePath.EndsWith('/'))
        {
            throw new InvalidOperationException("Configure Apis:BaseUrl with the gateway URL ending in '/'.");
        }

        services.AddTransient<ApplicationCultureHandler>();
        services.AddTransient<ActiveRole.HeaderHandler>();
        services.AddRbiApiClient<ICollateralApi, CollateralApi>("CollateralAppraisal", options =>
        {
            options.BaseUrl = baseUrl;
            options.Timeout = TimeSpan.FromSeconds(30);
        })
        .AddHttpMessageHandler<ApplicationCultureHandler>()
        .AddHttpMessageHandler<ActiveRole.HeaderHandler>()
        .AddRbiUserAccessToken();
    }
}
