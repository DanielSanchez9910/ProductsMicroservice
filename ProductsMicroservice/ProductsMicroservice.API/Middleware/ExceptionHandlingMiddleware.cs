namespace ProductsMicroservice.API.Middleware;

/// <summary>
/// Middleware que captura cualquier excepción no controlada de la API:
/// la registra en el log y responde con un error genérico 500.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (Exception ex)
        {
            // Registra el error (y el error interno, si existe)
            _logger.LogError(ex, "Excepción no controlada: {ExceptionType}: {Message}", ex.GetType().Name, ex.Message);

            if (ex.InnerException != null)
            {
                _logger.LogError(ex.InnerException, "Excepción interna: {ExceptionType}: {Message}",
                    ex.InnerException.GetType().Name, ex.InnerException.Message);
            }

            // Respuesta genérica: no se exponen detalles internos al cliente
            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            httpContext.Response.ContentType = "application/json";

            await httpContext.Response.WriteAsJsonAsync(new
            {
                Message = "Ocurrió un error interno en el servidor. Inténtalo de nuevo más tarde.",
                StatusCode = StatusCodes.Status500InternalServerError
            });
        }
    }
}

public static class ExceptionHandlingMiddlewareExtensions
{
    /// <summary>Agrega el middleware de manejo de excepciones al pipeline.</summary>
    public static IApplicationBuilder UseExceptionHandlingMiddleware(this IApplicationBuilder app)
    {
        return app.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}
