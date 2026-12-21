using System.Text.Json.Serialization;
using RWD.NumPicker.Core.Interfaces;
using RWD.NumPicker.Core.Models;
using RWD.NumPicker.Infrastructure.Options;
using RWD.NumPicker.Infrastructure.Providers;
using RWD.NumPicker.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.Configure<NumPickerOptions>(
    builder.Configuration.GetSection(NumPickerOptions.SectionName));

builder.Services.AddMemoryCache();
builder.Services.AddHttpClient<SodaGameProvider>();
builder.Services.AddHttpClient<OhioRssGameProvider>();
builder.Services.AddHttpClient<FloridaGameProvider>();

builder.Services.AddTransient<IGameDataProvider>(sp => sp.GetRequiredService<SodaGameProvider>());
builder.Services.AddTransient<IGameDataProvider>(sp => sp.GetRequiredService<OhioRssGameProvider>());
builder.Services.AddTransient<IGameDataProvider>(sp => sp.GetRequiredService<FloridaGameProvider>());
builder.Services.AddScoped<IGameAnalysisService, GameAnalysisService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/api/error");
}

app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    context.Response.Headers["Content-Security-Policy"] =
        "default-src 'self'; script-src 'self'; style-src 'self' 'unsafe-inline'; img-src 'self' data:; font-src 'self' data:; connect-src 'self'; frame-ancestors 'none'; object-src 'none';";
    await next();
});

app.UseDefaultFiles();
app.UseStaticFiles();

var api = app.MapGroup("/api");

api.MapGet("/health", () => Results.Ok(new { status = "ok", timestamp = DateTimeOffset.UtcNow }));

api.MapGet("/error", () => Results.Problem("An unexpected error occurred."));

api.MapGet("/games", (IGameAnalysisService service) =>
{
    var all = service.GetAllGames();
    var common = all.Where(g => g.Category == GameCategory.Common).ToList();
    var states = all
        .Where(g => g.Category == GameCategory.State && !string.IsNullOrWhiteSpace(g.StateCode))
        .GroupBy(g => new { Code = g.StateCode!, Name = g.StateName ?? g.StateCode! })
        .Select(group => new
        {
            stateCode = group.Key.Code,
            stateName = group.Key.Name,
            games = group.ToList()
        })
        .OrderBy(s => s.stateName)
        .ToList();

    return Results.Ok(new { common, states });
});

api.MapGet("/games/{group}/{slug}/analysis", async (
    string group,
    string slug,
    IGameAnalysisService service,
    CancellationToken cancellationToken) =>
{
    var result = await service.AnalyzeGameAsync(group, slug, cancellationToken);
    return result is null ? Results.NotFound(new { message = "Game not found." }) : Results.Ok(result);
});

app.MapFallbackToFile("index.html");

app.Run();
