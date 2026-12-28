using Autofac;
using Autofac.Extensions.DependencyInjection;
using Carglass.TechnicalAssessment.Backend.Api.Extensions;
using Carglass.TechnicalAssessment.Backend.Api.Middleware;
using Carglass.TechnicalAssessment.Backend.Dtos;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.AddSerilogLogging();

// Add services to the container.
builder.Services.AddControllers();
builder.Services.ConfigureApiBehavior();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services
    .AddEndpointsApiExplorer()
    .AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "Carglass Technical Assessment API",
            Version = "v1",
            Description = "API de gestión de clientes y productos."
        });

        options.SupportNonNullableReferenceTypes();

        var xmlFiles = new[]
        {
            $"{typeof(Program).Assembly.GetName().Name}.xml",
            $"{typeof(ClientDto).Assembly.GetName().Name}.xml"
        };

        foreach (var xmlFile in xmlFiles)
        {
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath);
            }
        }
    })
    .AddAutoMapper(typeof(Carglass.TechnicalAssessment.Backend.BL.Module).Assembly);

// Use and configure Autofac
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(containerBuilder =>
{
    containerBuilder
        .RegisterModule<Carglass.TechnicalAssessment.Backend.BL.Module>()
        .RegisterModule<Carglass.TechnicalAssessment.Backend.DL.Module>()
        .RegisterModule<Carglass.TechnicalAssessment.Backend.Dtos.Module>();
});

var app = builder.Build();

// Ponemos el logging primero para medir todas las peticiones, incluidas las que fallan.
app.UseMiddleware<RequestLoggingMiddleware>();

app.UseGlobalExceptionHandling();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger()
       .UseSwaggerUI();
}

app.UseHttpsRedirection()
   .UseAuthorization();

app.MapControllers();
app.Run();

// Visible para los tests de integración (WebApplicationFactory<Program>).
public partial class Program
{
}