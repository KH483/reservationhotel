using reservationhotel.Data;
using reservationhotel.Services;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using System.Diagnostics;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

// Health checks
builder.Services.AddHealthChecks()
    .AddCheck("self", () => Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy());

// Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Services
builder.Services.AddSingleton<DatabaseContext>();
builder.Services.AddSingleton<HotelService>();
builder.Services.AddSingleton<ChambreService>();
builder.Services.AddSingleton<UserService>();
builder.Services.AddSingleton<FactureService>();
builder.Services.AddSingleton<SaisonService>();
builder.Services.AddSingleton<ServiceHotelService>();
builder.Services.AddSingleton<PrixChambreService>();
builder.Services.AddSingleton<ServiceClientService>();
builder.Services.AddSingleton<RegleReductionService>();
builder.Services.AddSingleton<CalculPrixService>();
builder.Services.AddSingleton<ReservationService>();
builder.Services.AddSingleton<FacturePdfService>();
builder.Services.AddSingleton<AvisService>();

var app = builder.Build();

// Init DB + seed
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
    db.Initialiser();
    new DataSeeder(
        scope.ServiceProvider.GetRequiredService<HotelService>(),
        scope.ServiceProvider.GetRequiredService<ChambreService>(),
        scope.ServiceProvider.GetRequiredService<UserService>(),
        scope.ServiceProvider.GetRequiredService<SaisonService>(),
        scope.ServiceProvider.GetRequiredService<ServiceHotelService>(),
        scope.ServiceProvider.GetRequiredService<PrixChambreService>(),
        scope.ServiceProvider.GetRequiredService<ServiceClientService>(),
        scope.ServiceProvider.GetRequiredService<RegleReductionService>()
    ).Seed();
}

if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler("/Home/Error");

app.UseStaticFiles();
app.UseRouting();
app.UseSession();

// ── Health check endpoint (pour Kubernetes liveness/readiness probes) ─────────
app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        var result = JsonSerializer.Serialize(new
        {
            status = report.Status.ToString(),
            timestamp = DateTime.UtcNow,
            version = "1.0.0"
        });
        await context.Response.WriteAsync(result);
    }
});

// ── Metrics endpoint (pour Prometheus) ────────────────────────────────────────
// Métriques simples exposées manuellement (sans prometheus-net pour garder les dépendances minimales)
var requestCount = 0L;
var startTime = DateTime.UtcNow;

app.Use(async (context, next) =>
{
    if (context.Request.Path == "/metrics")
    {
        var uptime = (DateTime.UtcNow - startTime).TotalSeconds;
        var memoryMb = Process.GetCurrentProcess().WorkingSet64 / 1024.0 / 1024.0;
        context.Response.ContentType = "text/plain; version=0.0.4";
        await context.Response.WriteAsync(
            $"# HELP http_requests_total Total HTTP requests\n" +
            $"# TYPE http_requests_total counter\n" +
            $"http_requests_total {requestCount}\n" +
            $"# HELP process_uptime_seconds Application uptime in seconds\n" +
            $"# TYPE process_uptime_seconds gauge\n" +
            $"process_uptime_seconds {uptime:F2}\n" +
            $"# HELP process_memory_mb Memory usage in MB\n" +
            $"# TYPE process_memory_mb gauge\n" +
            $"process_memory_mb {memoryMb:F2}\n" +
            $"# HELP app_info Application info\n" +
            $"# TYPE app_info gauge\n" +
            $"app_info{{version=\"1.0.0\",env=\"{app.Environment.EnvironmentName}\"}} 1\n"
        );
        return;
    }
    Interlocked.Increment(ref requestCount);
    await next();
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
