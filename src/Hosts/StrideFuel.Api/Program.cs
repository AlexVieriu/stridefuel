var builder = WebApplication.CreateBuilder(args);

// Telemetry, health checks, service discovery, resilience.
builder.AddServiceDefaults();

// Postgres connection + its health check.
builder.AddNpgsqlDataSource("stridefuel");

var app = builder.Build();

// /health = API + Postgres. /alive = API only.
app.MapDefaultEndpoints();

app.Run();