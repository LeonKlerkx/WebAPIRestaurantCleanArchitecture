using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitectureRestaurant.API.Exceptions
{
    public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IHostEnvironment env) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            // Bepaal de details op basis van het type uitzondering
            var (statusCode, title) = exception switch
            {
                // Specifieke check op database gerelateerde fouten
                Microsoft.Data.SqlClient.SqlException or System.Data.Common.DbException
                    => (StatusCodes.Status503ServiceUnavailable, "Database fout"),

                // Timeouts (bijv. externe API of trage DB)
                TimeoutException
                    => (StatusCodes.Status504GatewayTimeout, "Time-out"),

                // De rest valt onder 'Interne Server Fout'
                _ => (StatusCodes.Status500InternalServerError, "Server error")
            };

            // Log de volledige fout (inclusief stacktrace) voor de developer
            logger.LogError(exception, "Fout opgevangen: {message}", exception.Message);

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Type = "https://datatracker.ietf.org/doc/html/rfc7231#section-6.6.1",
                // Laat alleen de volledige stack trace in de development omgeving zien
                Detail = env.IsDevelopment()
                            ? exception.Message
                            : "Er is een technische storing opgetreden. Probeer het later opnieuw."
            };

            httpContext.Response.StatusCode = statusCode;

            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }
}
