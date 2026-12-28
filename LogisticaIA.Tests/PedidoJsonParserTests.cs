using LogisticaIA.Api.Entities;
using LogisticaIA.Api.Exceptions;
using LogisticaIA.Api.Services;

namespace LogisticaIA.Tests;

public class PedidoJsonParserTests
{
    [Fact]
    public void Parsear_JsonValidoConOpcionalesNulos_DeserializaCorrectamente()
    {
        const string json = """
            {
              "origen": "Av. Colón 100",
              "destino": "Bv. San Juan 500",
              "horarioRetiro": null,
              "horarioEntrega": null,
              "remitenteNombre": null,
              "remitenteTelefono": null,
              "destinatarioNombre": null,
              "destinatarioTelefono": null,
              "descripcionPaquete": null,
              "quienPaga": "NoEspecificado",
              "montoCobro": null,
              "observaciones": null
            }
            """;

        var dto = PedidoJsonParser.Parsear(json);

        Assert.Equal("Av. Colón 100", dto.Origen);
        Assert.Equal("Bv. San Juan 500", dto.Destino);
        Assert.Equal("NoEspecificado", dto.QuienPaga);
        Assert.Null(dto.MontoCobro);
    }

    [Fact]
    public void Parsear_MontoComoStringYMayusculasMixtas_DeserializaCorrectamente()
    {
        const string json = """
            {
              "ORIGEN": "Centro",
              "Destino": "Nueva Córdoba",
              "quienpaga": "Destinatario",
              "montoCobro": "15000.50"
            }
            """;

        var dto = PedidoJsonParser.Parsear(json);

        Assert.Equal("Centro", dto.Origen);
        Assert.Equal("Nueva Córdoba", dto.Destino);
        Assert.Equal("Destinatario", dto.QuienPaga);
        Assert.Equal(15000.50m, dto.MontoCobro);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Parsear_VacioONulo_LanzaExternalServiceException(string? json)
    {
        Assert.Throws<ExternalServiceException>(() => PedidoJsonParser.Parsear(json!));
    }

    [Theory]
    [InlineData("null")]
    [InlineData("{origen: sin comillas")]
    [InlineData("{\"montoCobro\":\"no-numero\"}")]
    public void Parsear_JsonInvalidoOLiteralNull_LanzaExternalServiceException(string json)
    {
        Assert.Throws<ExternalServiceException>(() => PedidoJsonParser.Parsear(json));
    }

    [Theory]
    [InlineData("Remitente", ResponsablePago.Remitente)]
    [InlineData("  remitente  ", ResponsablePago.Remitente)]
    [InlineData("DESTINATARIO", ResponsablePago.Destinatario)]
    [InlineData("NoEspecificado", ResponsablePago.NoEspecificado)]
    public void ParsearResponsablePago_ValoresValidos_DevuelveEnumEsperado(string input, ResponsablePago esperado)
    {
        Assert.Equal(esperado, PedidoJsonParser.ParsearResponsablePago(input));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("Efectivo")]
    [InlineData("0")]
    [InlineData("1")]
    [InlineData("2")]
    public void ParsearResponsablePago_InvalidosONumericos_DevuelveNoEspecificado(string? input)
    {
        Assert.Equal(ResponsablePago.NoEspecificado, PedidoJsonParser.ParsearResponsablePago(input));
    }
}