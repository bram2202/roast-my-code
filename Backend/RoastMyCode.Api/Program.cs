using RoastMyCode.Api.Configuration;
using RoastMyCode.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Configuration ────────────────────────────────────────────────────────────
builder.Services.Configure<OllamaSettings>(
    builder.Configuration.GetSection(OllamaSettings.SectionName));

// ── HTTP Client ───────────────────────────────────────────────────────────────
builder.Services.AddHttpClient("ollama", (sp, client) =>
{
    var settings = builder.Configuration
        .GetSection(OllamaSettings.SectionName)
        .Get<OllamaSettings>() ?? new OllamaSettings();

    client.BaseAddress = new Uri(settings.BaseUrl);
    client.Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds);
});

// ── Application Services ──────────────────────────────────────────────────────
builder.Services.AddScoped<IOllamaClient, OllamaClient>();
builder.Services.AddScoped<IRoastService, RoastService>();

// ── Controllers ───────────────────────────────────────────────────────────────
builder.Services.AddControllers();

// ── CORS ──────────────────────────────────────────────────────────────────────
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? ["http://localhost:4200"];

builder.Services.AddCors(options =>
{
    options.AddPolicy("LocalFrontend", policy =>
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// ── Middleware ────────────────────────────────────────────────────────────────
app.UseCors("LocalFrontend");
app.UseAuthorization();
app.MapControllers();

app.Run();
