using dotenv.net;
using RBBH.CollateralAppraisal.Api.Extensions;
using RBBH.CollateralAppraisal.Infrastructure.Auth;
using RBBH.CollateralAppraisal.Infrastructure.Persistence;

// Isti lokalni konfiguracijski tok kao u ostalim aplikacijama: vrijednosti iz
// gitignored .env fajla postaju standardne .NET environment varijable.
DotEnv.Load(options: new DotEnvOptions(
    overwriteExistingVars: false,
    probeForEnv: true,
    probeLevelsToSearch: 4));

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApiServices(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

var app = builder.Build();

var authentication = app.Services.GetRequiredService<AuthenticationStartupStatus>();
if (!authentication.KeycloakEnabled)
    app.Logger.LogWarning("{AuthenticationStatus}", authentication.Message);

var databaseWarning = app.Services.GetService<DatabaseStartupWarning>();
if (databaseWarning is not null)
    app.Logger.LogWarning("{DatabaseWarning}", databaseWarning.Message);

await app.ApplyMigrationsAsync();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.ConfigurePipeline();

app.Run();

public partial class Program { }
