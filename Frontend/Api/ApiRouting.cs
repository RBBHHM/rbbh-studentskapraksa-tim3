namespace RBBH.CollateralAppraisal.Web.Api;

public sealed class ApiRouting(Uri serviceRoot, string routePrefix)
{
    public Uri ServiceRoot { get; } = serviceRoot;

    public string RelativePath(string path) => path.StartsWith("api/", StringComparison.Ordinal)
        ? routePrefix + path[4..]
        : path;

    public string ProfileDestination => new Uri(ServiceRoot, RelativePath("api/me")).GetLeftPart(UriPartial.Path);
}
