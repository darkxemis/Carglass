using Serilog;

namespace Carglass.TechnicalAssessment.Backend.Api.Extensions;

public static class SerilogExtensions
{
    public static WebApplicationBuilder AddSerilogLogging(this WebApplicationBuilder builder)
    {
        builder.Host.UseSerilog((context, configuration) =>
        {
            configuration
                .ReadFrom.Configuration(context.Configuration)
                .WriteTo.Console()
                .WriteTo.File(
                    Path.Combine(context.HostingEnvironment.ContentRootPath, "logs", "carglass-.log"),
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 7);
        });

        return builder;
    }
}
