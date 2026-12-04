using dotenv.net;
using RBBH.CollateralAppraisal.Api.Extensions;
using RBBH.CollateralAppraisal.Infrastructure.Auth;
using RBBH.CollateralAppraisal.Infrastructure.Persistence;

var currentDirectory = Directory.GetCurrentDirectory();
var repositoryRoot = Directory.GetParent(currentDirectory)?.FullName;
var envFiles = new List<string> { Path.Combine(currentDirectory, ".env") };
if (repositoryRoot is not null && File.Exists(Path.Combine(repositoryRoot, "CollateralAppraisal.slnx")))
    envFiles.Add(Path.Combine(repositoryRoot, ".env"));

DotEnv.Load(options: new DotEnvOptions(envFilePaths: envFiles, overwriteExistingVars: false));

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
