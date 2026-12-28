using System.Text.Json;
using LogisticaIA.Api.Exceptions;
using LogisticaIA.Api.Middlewares;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Logging.Abstractions;

namespace LogisticaIA.Tests;

public class ExceptionHandlingMiddlewareTests
{
    public static TheoryData<Exception, int, string> CasosDeError => new()
    {
        { new BadHttpRequestException("bad"), StatusCodes.Status400BadRequest, "La solicitud HTTP es inválida o está mal formada." },
        { new ArgumentException("arg"), StatusCodes.Status400BadRequest, "Uno o más parámetros enviados no son válidos." },
        { new ArgumentNullException("param"), StatusCodes.Status500InternalServerError, "Ocurrió un error interno inesperado." },
        { new TaskCanceledException("timeout"), StatusCodes.Status504GatewayTimeout, "El servicio externo tardó demasiado en responder. Intenta nuevamente." },
        { new TimeoutException("timeout"), StatusCodes.Status504GatewayTimeout, "El servicio externo tardó demasiado en responder. Intenta nuevamente." },
        { new HttpRequestException("down"), StatusCodes.Status502BadGateway, "No se pudo comunicar con el servicio externo de IA o devolvió un error." },
        { new ExternalServiceException("invalid"), StatusCodes.Status502BadGateway, "El servicio externo devolvió una respuesta inválida o incompleta." },
        { new JsonException("malformed"), StatusCodes.Status502BadGateway, "El servicio externo devolvió una respuesta inválida o incompleta." },
        { new InvalidOperationException("config"), StatusCodes.Status500InternalServerError, "Ocurrió un error interno inesperado." }
    };

    private static DefaultHttpContext CrearHttpContext() => new()
    {
        Response = { Body = new MemoryStream() }
    };

    private static string? LeerMensaje(HttpContext context)
    {
        context.Response.Body.Position = 0;
        using var doc = JsonDocument.Parse(context.Response.Body);
        return doc.RootElement.GetProperty("mensaje").GetString();
    }

    [Fact]
    public async Task InvokeAsync_SinExcepcion_NoModificaRespuesta()
    {
        var context = CrearHttpContext();
        var middleware = new ExceptionHandlingMiddleware(ctx =>
        {
            ctx.Response.StatusCode = StatusCodes.Status201Created;
            return Task.CompletedTask;
        }, NullLogger<ExceptionHandlingMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status201Created, context.Response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(CasosDeError))]
    public async Task InvokeAsync_MapeaExcepcionACodigoYMensaje(
        Exception excepcion,
        int statusEsperado,
        string mensajeEsperado)
    {
        var context = CrearHttpContext();
        var middleware = new ExceptionHandlingMiddleware(
            _ => throw excepcion,
            NullLogger<ExceptionHandlingMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        Assert.Equal(statusEsperado, context.Response.StatusCode);
        Assert.Equal("application/json; charset=utf-8", context.Response.ContentType);
        Assert.Equal(mensajeEsperado, LeerMensaje(context));
    }

    [Fact]
    public async Task InvokeAsync_SolicitudCanceladaPorCliente_Devuelve499()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        var context = CrearHttpContext();
        context.RequestAborted = cts.Token;

        var middleware = new ExceptionHandlingMiddleware(
            _ => throw new OperationCanceledException(cts.Token),
            NullLogger<ExceptionHandlingMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        Assert.Equal(499, context.Response.StatusCode);
        Assert.Equal(0, context.Response.Body.Length);
    }

    [Fact]
    public async Task InvokeAsync_RespuestaYaIniciada_RelanzaExcepcion()
    {
        var context = new DefaultHttpContext();
        context.Features.Set<IHttpResponseFeature>(new StartedResponseFeature());

        var middleware = new ExceptionHandlingMiddleware(
            _ => throw new InvalidOperationException("boom"),
            NullLogger<ExceptionHandlingMiddleware>.Instance);

        await Assert.ThrowsAsync<InvalidOperationException>(() => middleware.InvokeAsync(context));
    }

    private sealed class StartedResponseFeature : IHttpResponseFeature
    {
        public int StatusCode { get; set; } = StatusCodes.Status200OK;
        public string? ReasonPhrase { get; set; }
        public IHeaderDictionary Headers { get; set; } = new HeaderDictionary();
        public Stream Body { get; set; } = new MemoryStream();
        public bool HasStarted => true;
        public void OnStarting(Func<object, Task> callback, object state) { }
        public void OnCompleted(Func<object, Task> callback, object state) { }
    }
}