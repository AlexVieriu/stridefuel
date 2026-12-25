// Starts the whole app on the dev PC. Not used in production.
var builder = DistributedApplication.CreateBuilder(args);

// PostgreSQL in Docker; the volume keeps the data after a restart.
var db = builder.AddPostgres("postgres")
    .WithDataVolume()
    .AddDatabase("stridefuel");

// WithReference = passes the connection string. WaitFor = starts after Postgres is healthy.
builder.AddDotnetProject("api", "../../Hosts/StrideFuel.Api/StrideFuel.Api.csproj")
    .WithReference(db)
    .WaitFor(db)
    .WithHttpHealthCheck("/health");

// The login server. No database yet.
builder.AddDotnetProject("identity", "../../Hosts/StrideFuel.Identity/StrideFuel.Identity.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();

// Public for the smoke test.
public partial class Program;
