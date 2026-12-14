var builder = WebApplication.CreateBuilder(args);

// Telemetry + health checks + service discovery + resilience (StrideFuel.ServiceDefaults).
builder.AddServiceDefaults();

// NpgsqlDataSource from ConnectionStrings:stridefuel (set by the AppHost).
// Also adds a Postgres health check, so /health is Unhealthy when the database is down.
builder.AddNpgsqlDataSource("stridefuel");

var app = builder.Build();

// /health (Postgres + self) and /alive (self only).
app.MapDefaultEndpoints();

app.Run();
