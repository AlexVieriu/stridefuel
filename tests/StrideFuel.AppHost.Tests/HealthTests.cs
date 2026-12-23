using System.Net;
using Aspire.Hosting;
using Aspire.Hosting.Testing;
using Xunit;

namespace StrideFuel.AppHost.Tests;

public class HealthTests
{
    private static readonly TimeSpan StartTimeout = TimeSpan.FromMinutes(3);

    [Fact]
    public async Task ApiIsHealthyWhenTheWholeAppStarts()
    {
        // Arrange: build the real AppHost (same wiring as F5).
        var ct = TestContext.Current.CancellationToken;
        var appHost = await DistributedApplicationTestingBuilder.CreateAsync<Program>(ct);
        await using var app = await appHost.BuildAsync(ct);

        // Act: start Postgres + API, wait until the API reports healthy.
        await app.StartAsync(ct).WaitAsync(StartTimeout, ct);
        await app.ResourceNotifications.WaitForResourceHealthyAsync("api", ct).WaitAsync(StartTimeout, ct);

        using var http = app.CreateHttpClient("api");
        using var response = await http.GetAsync(new Uri("/health", UriKind.Relative), ct);

        // Assert: /health covers the API and its Postgres connection.
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
