using System.Text.Json;
using LogisticaIA.Api.Exceptions;

namespace LogisticaIA.Api.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OperationCanceledException ex) when (context.RequestAborted.IsCancellationRequested)
        {
            _logger.LogInformation(ex, "Solicitud cancelada por el cliente: {Method} {Path}",
                context.Request.Method, context.Request.Path);

            if (!context.Response.HasStarted)
            {
                context.Response.StatusCode = 499;
            }
        }
        catch (Exception ex)
        {
            if (context.Response.HasStarted)
            {
                _logger.LogError(ex, "Excepción no controlada tras iniciar la respuesta: {Method} {Path}",
                    context.Request.Method, context.Request.Path);
                throw;
            }

            var (statusCode, mensaje) = MapearExcepcion(ex);

            if (statusCode >= 500)
            {
                _logger.LogError(ex, "Error {StatusCode} en {Method} {Path}",
                    statusCode, context.Request.Method, context.Request.Path);
            }
            else
            {
                _logger.LogWarning(ex, "Error de solicitud {StatusCode} en {Method} {Path}",
                    statusCode, context.Request.Method, context.Request.Path);
            }

            await EscribirRespuestaAsync(context, statusCode, mensaje);
        }
    }

    private static (int StatusCode, string Mensaje) MapearExcepcion(Exception ex) => ex switch
    {
        BadHttpRequestException => (
            StatusCodes.Status400BadRequest,
            "La solicitud HTTP es inválida o está mal formada."),

        ArgumentNullException => (
            StatusCodes.Status500InternalServerError,
            "Ocurrió un error interno inesperado."),

        ArgumentException => (
            StatusCodes.Status400BadRequest,
            "Uno o más parámetros enviados no son válidos."),

        TaskCanceledException or TimeoutException => (
            StatusCodes.Status504GatewayTimeout,
            "El servicio externo tardó demasiado en responder. Intenta nuevamente."),

        HttpRequestException => (
            StatusCodes.Status502BadGateway,
            "No se pudo comunicar con el servicio externo de IA o devolvió un error."),

        ExternalServiceException or JsonException => (
            StatusCodes.Status502BadGateway,
            "El servicio externo devolvió una respuesta inválida o incompleta."),

        _ => (
            StatusCodes.Status500InternalServerError,
            "Ocurrió un error interno inesperado.")
    };

    private static Task EscribirRespuestaAsync(HttpContext context, int statusCode, string mensaje)
    {
        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json; charset=utf-8";

        var body = JsonSerializer.Serialize(new { mensaje }, JsonOptions);
        return context.Response.WriteAsync(body);
    }
}