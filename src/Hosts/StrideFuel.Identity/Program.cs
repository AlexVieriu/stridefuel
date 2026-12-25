var builder = WebApplication.CreateBuilder(args);

// Telemetry, health checks, service discovery, resilience.
builder.AddServiceDefaults();

// Duende: the login server.
builder.Services.AddIdentityServer();

var app = builder.Build();

// Turns on Duende's endpoints, such as /.well-known/openid-configuration.
app.UseIdentityServer();

app.MapDefaultEndpoints();

app.Run();
