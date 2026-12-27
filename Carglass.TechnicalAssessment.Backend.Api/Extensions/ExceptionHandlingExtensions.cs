using Carglass.TechnicalAssessment.Backend.Api.Errors;

namespace Carglass.TechnicalAssessment.Backend.Api.Extensions;

public static class ExceptionHandlingExtensions
{
    public static WebApplication UseGlobalExceptionHandling(this WebApplication app)
    {
        app.UseExceptionHandler(new ExceptionHandlerOptions
        {
            ExceptionHandler = context => ExceptionProblemDetails.WriteAsync(context, app.Environment)
        });

        return app;
    }
}
