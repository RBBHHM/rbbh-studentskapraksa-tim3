using RBBH.CollateralAppraisal.Api.Extensions;
using RBBH.CollateralAppraisal.Infrastructure.Auth;

using dotenv.net;

DotEnv.Load();

Console.WriteLine($"Server: {Environment.GetEnvironmentVariable("Database__ServerName")}");
Console.WriteLine($"Database: {Environment.GetEnvironmentVariable("Database__Name")}");
Console.WriteLine($"User: {Environment.GetEnvironmentVariable("Database__User")}");
Console.WriteLine($"Password: {Environment.GetEnvironmentVariable("Database__Password")}");

var builder = WebApplication.CreateBuilder(args);

// Lokalni override kredencijala — učitava se NAKON appsettings.Development.json.
// Fajl appsettings.Development.Local.json je gitignored i sadrži stvarne lozinke/secret-e.
// Kopiraj PropertyValuation/appsettings.Development.Local.json.example i popuni.
builder.Configuration
    .AddJsonFile("appsettings.Development.Local.json", optional: true, reloadOnChange: false);

builder.Services.AddApiServices(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

var app = builder.Build();

var authentication = app.Services.GetRequiredService<AuthenticationStartupStatus>();
if (!authentication.KeycloakEnabled)
    app.Logger.LogWarning("{AuthenticationStatus}", authentication.Message);

await app.ApplyMigrationsAsync();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.ConfigurePipeline();

app.Run();

public partial class Program { }
