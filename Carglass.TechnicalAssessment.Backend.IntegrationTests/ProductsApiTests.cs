using Carglass.TechnicalAssessment.Backend.Dtos;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Xunit;

namespace Carglass.TechnicalAssessment.Backend.IntegrationTests;

public class ProductsApiTests
{
    [Fact]
    public async Task GetAll_ReturnsSeedProduct()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var products = await client.GetFromJsonAsync<List<ProductDto>>("/products");

        Assert.NotNull(products);
        var seed = Assert.Single(products!);
        Assert.Equal(1111111, seed.Id);
        Assert.Equal("Cristal ventanilla delantera", seed.ProductName);
    }

    [Fact]
    public async Task ProductCrud_FullFlow_WorksFromEndpointToRepository()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        var dto = CreateValidDto(2222222);

        var createResponse = await client.PostAsJsonAsync("/products", dto);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var getResponse = await client.GetAsync("/products/2222222");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var created = await getResponse.Content.ReadFromJsonAsync<ProductDto>();
        Assert.NotNull(created);
        Assert.Equal(dto.ProductName, created!.ProductName);
        Assert.Equal(dto.SoldAt, created.SoldAt);

        dto.ProductName = "Luna trasera";
        var updateResponse = await client.PutAsJsonAsync("/products", dto);
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        var updated = await client.GetFromJsonAsync<ProductDto>("/products/2222222");
        Assert.NotNull(updated);
        Assert.Equal("Luna trasera", updated!.ProductName);

        var deleteRequest = new HttpRequestMessage(HttpMethod.Delete, "/products")
        {
            Content = JsonContent.Create(dto)
        };
        var deleteResponse = await client.SendAsync(deleteRequest);
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getDeletedResponse = await client.GetAsync("/products/2222222");
        Assert.Equal(HttpStatusCode.NotFound, getDeletedResponse.StatusCode);
        Assert.Equal(ErrorCodes.ProductNotFound, await ReadErrorCodeAsync(getDeletedResponse));
    }

    [Fact]
    public async Task GetById_UnknownId_ReturnsNotFoundWithErrorCode()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/products/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(ErrorCodes.ProductNotFound, await ReadErrorCodeAsync(response));
    }

    [Fact]
    public async Task Create_DuplicateId_ReturnsConflictWithErrorCode()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/products", CreateValidDto(1111111));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(ErrorCodes.ProductAlreadyExists, await ReadErrorCodeAsync(response));
    }

    [Fact]
    public async Task Create_InvalidProduct_ReturnsValidationProblemWithFieldErrors()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        var dto = CreateValidDto(20002);
        dto.ProductName = string.Empty;

        var response = await client.PostAsJsonAsync("/products", dto);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(ErrorCodes.ValidationError, json.RootElement.GetProperty("code").GetString());
        var errors = json.RootElement.GetProperty("errors");
        Assert.Equal(
            ErrorCodes.ProductNameRequired,
            Assert.Single(errors.GetProperty("productName").EnumerateArray()).GetString());
    }

    [Fact]
    public async Task Create_WithExampleJsonFromSpec_AcceptsDateWithSpace()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        var content = new StringContent(
            "{\"id\":3333333,\"productName\":\"Cristal ventanilla delantera\"," +
            "\"productType\":25,\"numTerminal\":933933933,\"soldAt\":\"2019-01-09 14:26:17\"}",
            Encoding.UTF8,
            "application/json");

        var response = await client.PostAsync("/products", content);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var product = await client.GetFromJsonAsync<ProductDto>("/products/3333333");
        Assert.NotNull(product);
        Assert.Equal(new DateTime(2019, 1, 9, 14, 26, 17), product!.SoldAt);

        var responseJson = await (await client.GetAsync("/products/3333333")).Content.ReadAsStringAsync();
        Assert.Contains("\"soldAt\":\"2019-01-09 14:26:17\"", responseJson);
    }

    [Fact]
    public async Task Create_WithInvalidDateFormat_ReturnsValidationProblem()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        var content = new StringContent(
            "{\"id\":4444444,\"productName\":\"Parabrisas\"," +
            "\"productType\":25,\"numTerminal\":933933933,\"soldAt\":\"no-es-una-fecha\"}",
            Encoding.UTF8,
            "application/json");

        var response = await client.PostAsync("/products", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(ErrorCodes.ValidationError, await ReadErrorCodeAsync(response));
    }

    [Fact]
    public async Task Update_UnknownProduct_ReturnsNotFoundWithErrorCode()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.PutAsJsonAsync("/products", CreateValidDto(999));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(ErrorCodes.ProductNotFound, await ReadErrorCodeAsync(response));
    }

    [Fact]
    public async Task Update_InvalidProduct_ReturnsValidationProblemWithFieldErrors()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        var dto = CreateValidDto(1111111);
        dto.ProductName = new string('a', 101);

        var response = await client.PutAsJsonAsync("/products", dto);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(ErrorCodes.ValidationError, json.RootElement.GetProperty("code").GetString());
        var errors = json.RootElement.GetProperty("errors");
        Assert.Equal(
            ErrorCodes.ProductNameTooLong,
            Assert.Single(errors.GetProperty("productName").EnumerateArray()).GetString());
    }

    [Fact]
    public async Task Delete_UnknownProduct_ReturnsNotFoundWithErrorCode()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        var request = new HttpRequestMessage(HttpMethod.Delete, "/products")
        {
            Content = JsonContent.Create(CreateValidDto(999))
        };

        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(ErrorCodes.ProductNotFound, await ReadErrorCodeAsync(response));
    }

    private static ProductDto CreateValidDto(int id)
    {
        return new ProductDto
        {
            Id = id,
            ProductName = "Parabrisas",
            ProductType = 10,
            NumTerminal = 123456789,
            SoldAt = new DateTime(2020, 5, 1, 10, 0, 0)
        };
    }

    private static async Task<string?> ReadErrorCodeAsync(HttpResponseMessage response)
    {
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return json.RootElement.GetProperty("code").GetString();
    }
}
