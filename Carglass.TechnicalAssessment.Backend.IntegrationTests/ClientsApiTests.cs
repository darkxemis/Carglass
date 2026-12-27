using Carglass.TechnicalAssessment.Backend.Dtos;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace Carglass.TechnicalAssessment.Backend.IntegrationTests;

public class ClientsApiTests
{
    [Fact]
    public async Task GetAll_ReturnsSeedClient()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var clients = await client.GetFromJsonAsync<List<ClientDto>>("/clients");

        Assert.NotNull(clients);
        var seed = Assert.Single(clients!);
        Assert.Equal(1, seed.Id);
    }

    [Fact]
    public async Task ClientCrud_FullFlow_WorksFromEndpointToRepository()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        var dto = CreateValidDto(12345);

        var createResponse = await client.PostAsJsonAsync("/clients", dto);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var getResponse = await client.GetAsync("/clients/12345");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var created = await getResponse.Content.ReadFromJsonAsync<ClientDto>();
        Assert.NotNull(created);
        Assert.Equal(dto.Email, created!.Email);

        dto.Email = "actualizado@sample.com";
        var updateResponse = await client.PutAsJsonAsync("/clients", dto);
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        var updated = await client.GetFromJsonAsync<ClientDto>("/clients/12345");
        Assert.NotNull(updated);
        Assert.Equal("actualizado@sample.com", updated!.Email);

        var deleteRequest = new HttpRequestMessage(HttpMethod.Delete, "/clients")
        {
            Content = JsonContent.Create(dto)
        };
        var deleteResponse = await client.SendAsync(deleteRequest);
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getDeletedResponse = await client.GetAsync("/clients/12345");
        Assert.Equal(HttpStatusCode.NotFound, getDeletedResponse.StatusCode);
        Assert.Equal(ErrorCodes.ClientNotFound, await ReadErrorCodeAsync(getDeletedResponse));
    }

    [Fact]
    public async Task GetById_UnknownId_ReturnsNotFoundWithErrorCode()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/clients/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(ErrorCodes.ClientNotFound, await ReadErrorCodeAsync(response));
    }

    [Fact]
    public async Task Create_DuplicateId_ReturnsConflictWithErrorCode()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/clients", CreateValidDto(1));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(ErrorCodes.ClientAlreadyExists, await ReadErrorCodeAsync(response));
    }

    [Fact]
    public async Task Create_InvalidClient_ReturnsValidationProblemWithFieldErrors()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        var dto = CreateValidDto(20002);
        dto.DocType = string.Empty;
        dto.Email = "no-es-un-email";

        var response = await client.PostAsJsonAsync("/clients", dto);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(ErrorCodes.ValidationError, json.RootElement.GetProperty("code").GetString());
        var errors = json.RootElement.GetProperty("errors");
        Assert.Equal(
            ErrorCodes.ValidationError,
            Assert.Single(errors.GetProperty("docType").EnumerateArray()).GetString());
        Assert.Equal(
            ErrorCodes.ValidationError,
            Assert.Single(errors.GetProperty("email").EnumerateArray()).GetString());
    }

    [Fact]
    public async Task Update_UnknownClient_ReturnsNotFoundWithErrorCode()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.PutAsJsonAsync("/clients", CreateValidDto(999));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(ErrorCodes.ClientNotFound, await ReadErrorCodeAsync(response));
    }

    [Fact]
    public async Task Update_InvalidClient_ReturnsValidationProblemWithFieldErrors()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        var dto = CreateValidDto(1);
        dto.Email = "no-es-un-email";

        var response = await client.PutAsJsonAsync("/clients", dto);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(ErrorCodes.ValidationError, json.RootElement.GetProperty("code").GetString());
        var errors = json.RootElement.GetProperty("errors");
        Assert.Equal(
            ErrorCodes.ValidationError,
            Assert.Single(errors.GetProperty("email").EnumerateArray()).GetString());
    }

    [Fact]
    public async Task Delete_UnknownClient_ReturnsNotFoundWithErrorCode()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        var request = new HttpRequestMessage(HttpMethod.Delete, "/clients")
        {
            Content = JsonContent.Create(CreateValidDto(999))
        };

        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(ErrorCodes.ClientNotFound, await ReadErrorCodeAsync(response));
    }

    private static ClientDto CreateValidDto(int id)
    {
        return new ClientDto
        {
            Id = id,
            DocType = "nif",
            DocNum = "22334455F",
            Email = "cliente@sample.com",
            GivenName = "Cliente",
            FamilyName1 = "Prueba",
            Phone = "600000000"
        };
    }

    private static async Task<string?> ReadErrorCodeAsync(HttpResponseMessage response)
    {
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return json.RootElement.GetProperty("code").GetString();
    }
}
