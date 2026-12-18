using Microsoft.EntityFrameworkCore;
using StevenTechnologyApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<StevenDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Steven")));

var app = builder.Build();

var technologies = app.MapGroup("/technologies");

technologies.MapGet("/", async (StevenDbContext db) =>
    await db.Technologies.ToListAsync());

technologies.MapGet("/{shortName}", async (string shortName, StevenDbContext db) =>
    await db.Technologies.FindAsync(shortName) is Technology technology
        ? Results.Ok(technology)
        : Results.NotFound());

technologies.MapPost("/", async (Technology technology, StevenDbContext db) =>
{
    if (await db.Technologies.FindAsync(technology.ShortName) is not null)
        return Results.Conflict();

    db.Technologies.Add(technology);
    await db.SaveChangesAsync();
    return Results.Created($"/technologies/{technology.ShortName}", technology);
});

technologies.MapPut("/{shortName}", async (string shortName, Technology input, StevenDbContext db) =>
{
    if (await db.Technologies.FindAsync(shortName) is not Technology technology)
        return Results.NotFound();

    technology.FullName = input.FullName;
    technology.Description = input.Description;
    await db.SaveChangesAsync();
    return Results.NoContent();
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
