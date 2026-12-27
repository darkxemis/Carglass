using Carglass.TechnicalAssessment.Backend.Dtos;
using Carglass.TechnicalAssessment.Backend.IntegrationTests.Controllers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Text.Json;
using Xunit;

namespace Carglass.TechnicalAssessment.Backend.IntegrationTests;

public class GlobalExceptionHandlingTests
{
    [Fact]
    public async Task UnhandledException_InProduction_ReturnsProblemDetailsWithoutInternalDetail()
    {
        using var factory = CreateFactory("Production");
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/__test/exceptions/unhandled");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadAsStringAsync();
        using var json = JsonDocument.Parse(body);
        Assert.Equal(ErrorCodes.InternalError, json.RootElement.GetProperty("code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(json.RootElement.GetProperty("traceId").GetString()));
        Assert.False(json.RootElement.TryGetProperty("exception", out _));
        Assert.DoesNotContain("detalle interno", body);
    }

    [Fact]
    public async Task UnhandledException_InDevelopment_IncludesExceptionDetail()
    {
        using var factory = CreateFactory("Development");
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/__test/exceptions/unhandled");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        using var json = JsonDocument.Parse(body);
        Assert.Equal(ErrorCodes.InternalError, json.RootElement.GetProperty("code").GetString());
        var exception = json.RootElement.GetProperty("exception").GetString();
        Assert.Contains("detalle interno", exception);
    }

    [Fact]
    public async Task AppException_NotFound_Returns404WithErrorCode()
    {
        using var factory = CreateFactory("Production");
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/__test/exceptions/not-found");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        using var json = JsonDocument.Parse(body);
        Assert.Equal("ERRORS.TEST.NOT_FOUND", json.RootElement.GetProperty("code").GetString());
        Assert.False(json.RootElement.TryGetProperty("errors", out _));
    }

    [Fact]
    public async Task AppException_Validation_Returns400WithFieldErrors()
    {
        using var factory = CreateFactory("Production");
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/__test/exceptions/validation");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        using var json = JsonDocument.Parse(body);
        Assert.Equal(ErrorCodes.ValidationError, json.RootElement.GetProperty("code").GetString());
        var docNumErrors = json.RootElement.GetProperty("errors").GetProperty("docNum");
        Assert.Equal("ERRORS.TEST.DOC_NUM_INVALID_NIF", Assert.Single(docNumErrors.EnumerateArray()).GetString());
    }

    private static WebApplicationFactory<Program> CreateFactory(string environment)
    {
        return new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment(environment);
                builder.ConfigureServices(services =>
                {
                    services.AddControllers().AddApplicationPart(typeof(TestExceptionsController).Assembly);
                });
            });
    }
}
