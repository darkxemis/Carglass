using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using Xunit;

namespace Carglass.TechnicalAssessment.Backend.IntegrationTests;

public class HealthCheckTests
{
    [Theory]
    [InlineData("/healthcheck")]
    [InlineData("/healthcheck/keepalive")]
    public async Task KeepAlive_ReturnsOk(string url)
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.GetAsync(url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
