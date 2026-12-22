using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using StevenTechnologyApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<StevenDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Steven")));
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapOpenApi();
app.MapScalarApiReference();

// On Azure this app setting is a Key Vault reference to the ApiKey secret in kv-steven.
var configuredApiKey = app.Configuration["ApiKey"];

// If App Service can't resolve the reference, the setting holds the reference text itself, which must never work as a key.
var apiKeyIsConfigured = !string.IsNullOrWhiteSpace(configuredApiKey)
    && !configuredApiKey.StartsWith("@Microsoft.KeyVault", StringComparison.OrdinalIgnoreCase);

if (!apiKeyIsConfigured)
    app.Logger.LogError("ApiKey is not configured. Add and Remove will reject every request.");

bool IsValidApiKey(string? apiKey) =>
    apiKeyIsConfigured
    && apiKey is not null
    && CryptographicOperations.FixedTimeEquals(
        Encoding.UTF8.GetBytes(apiKey), Encoding.UTF8.GetBytes(configuredApiKey!));

var technologies = app.MapGroup("/technologies");

technologies.MapGet("/", async (StevenDbContext db) =>
    await db.Technologies.ToListAsync());

technologies.MapPost("/", async (
    [FromHeader(Name = "X-Api-Key")] string? apiKey, Technology technology, StevenDbContext db) =>
{
    if (!IsValidApiKey(apiKey))
        return Results.Unauthorized();

    if (await db.Technologies.FindAsync(technology.ShortName) is not null)
        return Results.Conflict();

    db.Technologies.Add(technology);
    await db.SaveChangesAsync();
    return Results.Created((string?)null, technology);
});

technologies.MapDelete("/{shortName}", async (
    [FromHeader(Name = "X-Api-Key")] string? apiKey, string shortName, StevenDbContext db) =>
{
    if (!IsValidApiKey(apiKey))
        return Results.Unauthorized();

    if (await db.Technologies.FindAsync(shortName) is not Technology technology)
        return Results.NotFound();

    db.Technologies.Remove(technology);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();
