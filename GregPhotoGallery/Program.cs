using Azure.Identity;
using Azure.Storage.Blobs;
using GregPhotoGallery;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddSingleton(new BlobContainerClient(
    new Uri(builder.Configuration["PhotosContainerUrl"]!), new DefaultAzureCredential()));

// The database pauses when idle and takes about a minute to wake, hence the retries and the long Connect Timeout.
builder.Services.AddDbContext<GregDbContext>(options => options.UseSqlServer(
    builder.Configuration.GetConnectionString("Greg"), sql => sql.EnableRetryOnFailure()));
builder.Services.AddScoped<Gallery>();

var app = builder.Build();

// App Service signs users in before requests get here. If that is ever switched off or
// set to let anonymous requests through, refuse them instead of showing the photos.
if (!app.Environment.IsDevelopment())
{
    var signInIsOn = string.Equals(
        app.Configuration["WEBSITE_AUTH_ENABLED"], "true", StringComparison.OrdinalIgnoreCase);

    if (!signInIsOn)
        app.Logger.LogError("App Service authentication is off. Every request will be rejected.");

    app.Use(async (context, next) =>
    {
        if (signInIsOn && !string.IsNullOrEmpty(context.Request.Headers["X-MS-CLIENT-PRINCIPAL-ID"]))
            await next();
        else
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
    });
}

app.MapRazorPages();

app.Run();
