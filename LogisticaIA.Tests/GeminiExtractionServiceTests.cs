using System.Net;
using System.Text;
using LogisticaIA.Api.Exceptions;
using LogisticaIA.Api.Services;
using Microsoft.Extensions.Configuration;

namespace LogisticaIA.Tests;

public class GeminiExtractionServiceTests
{
    private static GeminiExtractionService CrearServicio(
        StubHttpMessageHandler handler,
        string? apiKey = "test-key",
        string? model = "gemini-test")
    {
        var values = new Dictionary<string, string?>();
        if (apiKey is not null) values["Gemini:ApiKey"] = apiKey;
        if (model is not null) values["Gemini:Model"] = model;

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(values)
            .Build();

        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://generativelanguage.googleapis.com/")
        };

        return new GeminiExtractionService(httpClient, configuration);
    }

    private static HttpResponseMessage CrearRespuesta(HttpStatusCode status, string json) =>
        new(status)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

    [Fact]
    public void Constructor_SinApiKey_LanzaInvalidOperationException()
    {
        var handler = new StubHttpMessageHandler(_ => CrearRespuesta(HttpStatusCode.OK, "{}"));
        Assert.Throws<InvalidOperationException>(() => CrearServicio(handler, apiKey: null));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_ModelAusenteOVacio_LanzaInvalidOperationException(string? model)
    {
        var handler = new StubHttpMessageHandler(_ => CrearRespuesta(HttpStatusCode.OK, "{}"));
        Assert.Throws<InvalidOperationException>(() => CrearServicio(handler, model: model));
    }

    [Fact]
    public async Task ExtraerJsonPedidoAsync_RespuestaValida_EnviaHeaderYModeloYDevuelveTexto()
    {
        const string jsonExtraido = """{"origen":"A","destino":"B","quienPaga":"Remitente"}""";
        const string respuestaGemini = """
            {
              "candidates": [
                {
                  "finishReason": "STOP",
                  "content": {
                    "parts": [
                      { "text": "{\"origen\":\"A\",\"destino\":\"B\",\"quienPaga\":\"Remitente\"}" }
                    ]
                  }
                }
              ]
            }
            """;

        var handler = new StubHttpMessageHandler(_ => CrearRespuesta(HttpStatusCode.OK, respuestaGemini));
        var service = CrearServicio(handler, model: " gemini-test ");

        var resultado = await service.ExtraerJsonPedidoAsync("De A a B");

        Assert.Equal(jsonExtraido, resultado);
        Assert.Equal("/v1beta/models/gemini-test:generateContent", handler.UltimaRequest?.RequestUri?.PathAndQuery);
        Assert.Equal("test-key", handler.UltimaRequest!.Headers.GetValues("x-goog-api-key").Single());
    }

    [Fact]
    public async Task ExtraerJsonPedidoAsync_HttpError_LanzaHttpRequestException()
    {
        var handler = new StubHttpMessageHandler(_ => CrearRespuesta(HttpStatusCode.ServiceUnavailable, "caído"));
        var service = CrearServicio(handler);

        var ex = await Assert.ThrowsAsync<HttpRequestException>(() => service.ExtraerJsonPedidoAsync("De A a B"));
        Assert.Contains("503", ex.Message);
    }

    [Theory]
    [InlineData("no-es-json")]
    [InlineData("{}")]
    [InlineData("""{"candidates":[]}""")]
    [InlineData("""{"candidates":[{"finishReason":"SAFETY","content":{"parts":[{"text":"{}"}]}}]}""")]
    [InlineData("""{"candidates":[{"finishReason":"STOP","content":{"parts":[]}}]}""")]
    [InlineData("""{"candidates":[{"finishReason":"STOP","content":{"parts":[{"text":"   "}]}}]}""")]
    public async Task ExtraerJsonPedidoAsync_RespuestaInvalida_LanzaExternalServiceException(string body)
    {
        var handler = new StubHttpMessageHandler(_ => CrearRespuesta(HttpStatusCode.OK, body));
        var service = CrearServicio(handler);

        await Assert.ThrowsAsync<ExternalServiceException>(() => service.ExtraerJsonPedidoAsync("De A a B"));
    }

    private sealed class StubHttpMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;
        public HttpRequestMessage? UltimaRequest { get; private set; }

        public StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
        {
            _responder = responder;
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            UltimaRequest = request;
            return Task.FromResult(_responder(request));
        }
    }
}