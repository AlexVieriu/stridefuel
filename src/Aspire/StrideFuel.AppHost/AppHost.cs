// Starts the whole app locally and wires the parts together (orchestration). Not used in production.
var builder = DistributedApplication.CreateBuilder(args);

// Postgres in a Docker container, with one database: "stridefuel".
// A data volume keeps the data when the container restarts.
var db = builder.AddPostgres("postgres")
    .WithDataVolume()
    .AddDatabase("stridefuel");

// The API, by path (relative to this AppHost folder). Aspire 17 replaced AddProject<Projects.X>() with this.
// It gets the connection string as ConnectionStrings__stridefuel (WithReference)
// and starts only after Postgres answers (WaitFor). The dashboard shows it green when /health is OK.
builder.AddDotnetProject("api", "../../Hosts/StrideFuel.Api/StrideFuel.Api.csproj")
    .WithReference(db)
    .WaitFor(db)
    .WithHttpHealthCheck("/health");

builder.Build().Run();

// Public so the smoke test (StrideFuel.AppHost.Tests) can point at this assembly.
public partial class Program;
