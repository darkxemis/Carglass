using Carglass.TechnicalAssessment.Backend.Api.Errors;
using Carglass.TechnicalAssessment.Backend.Api.Extensions;
using Carglass.TechnicalAssessment.Backend.BL.Enums;
using Carglass.TechnicalAssessment.Backend.BL.Exceptions;
using Carglass.TechnicalAssessment.Backend.Dtos;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using System.Text.Json;
using Xunit;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Errors;

public class ExceptionProblemDetailsTests
{
    [Fact]
    public void AppException_Validation_Returns400WithCodeAndFieldErrors()
    {
        var errors = new Dictionary<string, string[]>
        {
            ["docNum"] = new[] { "ERRORS.TEST.DOC_NUM_INVALID_NIF" }
        };
        var exception = new AppException(
            ErrorCategory.Validation,
            ErrorCodes.ValidationError,
            "El cliente no cumple los requisitos de validación.",
            errors);
        var context = CreateContext();

        var problem = ExceptionProblemDetails.CreateProblemDetails(
            context,
            exception,
            new FakeHostEnvironment(Environments.Production));

        Assert.Equal(StatusCodes.Status400BadRequest, problem.Status);
        Assert.Equal("Error de validación", problem.Title);
        Assert.Equal(exception.Message, problem.Detail);
        Assert.Equal(ErrorCodes.ValidationError, problem.Extensions["code"]);
        Assert.Equal(context.GetTraceId(), problem.Extensions["traceId"]);
        Assert.Same(errors, problem.Extensions["errors"]);
    }

    [Theory]
    [InlineData(ErrorCategory.NotFound, "ERRORS.TEST.NOT_FOUND", StatusCodes.Status404NotFound, "Recurso no encontrado")]
    [InlineData(ErrorCategory.Conflict, "ERRORS.TEST.ALREADY_EXISTS", StatusCodes.Status409Conflict, "Conflicto")]
    public void AppException_MapsCategoryToStatus(
        ErrorCategory category,
        string code,
        int expectedStatus,
        string expectedTitle)
    {
        var context = CreateContext();
        var exception = new AppException(category, code, "Mensaje de negocio");

        var problem = ExceptionProblemDetails.CreateProblemDetails(
            context,
            exception,
            new FakeHostEnvironment(Environments.Production));

        Assert.Equal(expectedStatus, problem.Status);
        Assert.Equal(expectedTitle, problem.Title);
        Assert.Equal(code, problem.Extensions["code"]);
        Assert.False(problem.Extensions.ContainsKey("errors"));
    }

    [Fact]
    public void AppException_UnknownCategory_Returns500()
    {
        var context = CreateContext();
        var exception = new AppException((ErrorCategory)99, "ERRORS.UNKNOWN", "detalle interno");

        var problem = ExceptionProblemDetails.CreateProblemDetails(
            context,
            exception,
            new FakeHostEnvironment(Environments.Production));

        Assert.Equal(StatusCodes.Status500InternalServerError, problem.Status);
        Assert.Equal(ErrorCodes.InternalError, problem.Extensions["code"]);
        Assert.False(problem.Extensions.ContainsKey("exception"));
        Assert.DoesNotContain("detalle interno", JsonSerializer.Serialize(problem));
    }

    [Fact]
    public void UnhandledException_InProduction_Returns500WithoutInternalDetails()
    {
        var context = CreateContext();
        var exception = new InvalidOperationException("detalle interno");

        var problem = ExceptionProblemDetails.CreateProblemDetails(
            context,
            exception,
            new FakeHostEnvironment(Environments.Production));

        Assert.Equal(StatusCodes.Status500InternalServerError, problem.Status);
        Assert.Equal(ErrorCodes.InternalError, problem.Extensions["code"]);
        Assert.Equal(context.GetTraceId(), problem.Extensions["traceId"]);
        Assert.False(problem.Extensions.ContainsKey("exception"));
        Assert.DoesNotContain("detalle interno", JsonSerializer.Serialize(problem));
    }

    [Fact]
    public void UnhandledException_InDevelopment_IncludesExceptionDetail()
    {
        var context = CreateContext();
        var exception = new InvalidOperationException("detalle interno");

        var problem = ExceptionProblemDetails.CreateProblemDetails(
            context,
            exception,
            new FakeHostEnvironment(Environments.Development));

        Assert.Equal(StatusCodes.Status500InternalServerError, problem.Status);
        Assert.Equal(ErrorCodes.InternalError, problem.Extensions["code"]);
        var detail = Assert.IsType<string>(problem.Extensions["exception"]);
        Assert.Contains("detalle interno", detail);
        Assert.Contains(nameof(InvalidOperationException), detail);
    }

    [Fact]
    public void ErrorCodes_UseTranslationKeyFormat()
    {
        Assert.Equal("ERRORS.VALIDATION_ERROR", ErrorCodes.ValidationError);
        Assert.Equal("ERRORS.INTERNAL_ERROR", ErrorCodes.InternalError);
    }

    [Fact]
    public async Task WriteAsync_WithExceptionFeature_WritesProblemDetailsJson()
    {
        var context = CreateContext("trace-write");
        context.Response.Body = new MemoryStream();
        var expectedTraceId = context.GetTraceId();
        context.Features.Set<IExceptionHandlerFeature>(new ExceptionHandlerFeature
        {
            Error = new InvalidOperationException("detalle interno")
        });

        await ExceptionProblemDetails.WriteAsync(context, new FakeHostEnvironment(Environments.Production));

        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        Assert.Equal("application/problem+json; charset=utf-8", context.Response.ContentType);
        context.Response.Body.Position = 0;
        var body = await new StreamReader(context.Response.Body).ReadToEndAsync();
        using var json = JsonDocument.Parse(body);
        Assert.Equal(ErrorCodes.InternalError, json.RootElement.GetProperty("code").GetString());
        Assert.Equal(expectedTraceId, json.RootElement.GetProperty("traceId").GetString());
        Assert.False(json.RootElement.TryGetProperty("exception", out _));
    }

    [Fact]
    public async Task WriteAsync_WithoutExceptionFeature_DoesNothing()
    {
        var context = CreateContext();
        context.Response.Body = new MemoryStream();

        await ExceptionProblemDetails.WriteAsync(context, new FakeHostEnvironment(Environments.Production));

        Assert.Equal(StatusCodes.Status200OK, context.Response.StatusCode);
        Assert.Equal(0, context.Response.Body.Length);
    }

    private static DefaultHttpContext CreateContext(string traceId = "trace-test")
    {
        return new DefaultHttpContext
        {
            TraceIdentifier = traceId
        };
    }

    private sealed class FakeHostEnvironment : IHostEnvironment
    {
        public FakeHostEnvironment(string environmentName) => EnvironmentName = environmentName;

        public string EnvironmentName { get; set; }
        public string ApplicationName { get; set; } = "Tests";
        public string ContentRootPath { get; set; } = string.Empty;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}
