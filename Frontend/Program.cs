using Microsoft.AspNetCore.DataProtection;
using RBBH.CollateralAppraisal.Web.Api;
using RBBH.CollateralAppraisal.Web.Components;
using RBBH.CollateralAppraisal.Web.Security;
using RBI.Authentication;
using RBI.Hosting;
using RBI.Localization;

var builder = WebApplication.CreateBuilder(args);
var identity = IdentityConfiguration.Resolve(builder.Configuration, builder.Environment);

builder.Services.AddSingleton(identity);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddRbiHosting();
builder.Services.AddRbiLocalization(options => options.DefaultCulture = "bs");
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

if (identity.Enabled)
{
    var cache = builder.Configuration.GetConnectionString("SessionCache");
    if (!string.IsNullOrWhiteSpace(cache))
    {
        builder.Services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = cache;
            options.InstanceName = "CollateralAppraisal:";
        });
    }
    else if (builder.Environment.IsDevelopment())
        builder.Services.AddDistributedMemoryCache();
    else
        throw new InvalidOperationException("Configure ConnectionStrings:SessionCache.");

    var keyPath = builder.Configuration["DataProtection:KeyDirectory"];
    if (!string.IsNullOrWhiteSpace(keyPath))
    {
        builder.Services.AddDataProtection()
            .SetApplicationName("RBBH.CollateralAppraisal.Web")
            .PersistKeysToFileSystem(new DirectoryInfo(keyPath));
    }
    else if (!builder.Environment.IsDevelopment())
        throw new InvalidOperationException("Configure DataProtection:KeyDirectory.");

    builder.Services.AddRbiAuthentication(builder.Configuration);
}
else
    builder.Services.AddAuthentication();

builder.Services.AddAppApi(builder.Configuration, builder.Environment, identity);

var app = builder.Build();
app.UseRbiHosting();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseRbiLocalization();
app.UseAuthorization();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRbiLocalizationEndpoints();
if (identity.Enabled)
    app.MapRbiAuthenticationEndpoints();

var components = app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
if (identity.Enabled)
    components.RequireAuthorization();
else
    components.AllowAnonymous();
app.Run();
