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

var technologies = app.MapGroup("/technologies");

technologies.MapGet("/", async (StevenDbContext db) =>
    await db.Technologies.ToListAsync());

technologies.MapPost("/", async (Technology technology, StevenDbContext db) =>
{
    if (await db.Technologies.FindAsync(technology.ShortName) is not null)
        return Results.Conflict();

    db.Technologies.Add(technology);
    await db.SaveChangesAsync();
    return Results.Created((string?)null, technology);
});

technologies.MapDelete("/{shortName}", async (string shortName, StevenDbContext db) =>
{
    if (await db.Technologies.FindAsync(shortName) is not Technology technology)
        return Results.NotFound();

    db.Technologies.Remove(technology);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();
