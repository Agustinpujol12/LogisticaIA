using LogisticaIA.Api.DTOs;
using LogisticaIA.Api.Services;

namespace LogisticaIA.Tests;

public class PedidoValidatorTests
{
    private static PedidoExtraidoDto CrearDtoValido(
        string? origen = "Av. Colón 100",
        string? destino = "Bv. San Juan 500",
        string? quienPaga = "Remitente",
        decimal? montoCobro = 5000m) => new(
            Origen: origen,
            Destino: destino,
            HorarioRetiro: null,
            HorarioEntrega: null,
            RemitenteNombre: null,
            RemitenteTelefono: null,
            DestinatarioNombre: null,
            DestinatarioTelefono: null,
            DescripcionPaquete: null,
            QuienPaga: quienPaga,
            MontoCobro: montoCobro,
            Observaciones: null);

    [Fact]
    public void Validar_PedidoValido_DevuelveValidoSinErrores()
    {
        var resultado = PedidoValidator.Validar(CrearDtoValido());

        Assert.True(resultado.EsValido);
        Assert.Empty(resultado.Errores);
    }

    [Fact]
    public void Validar_DtoNulo_LanzaArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => PedidoValidator.Validar(null!));
    }

    [Theory]
    [InlineData(null, "obligatorio")]
    [InlineData("   ", "obligatorio")]
    [InlineData("ab", "al menos 3")]
    [InlineData("  ab  ", "al menos 3")]
    public void Validar_OrigenInvalido_DevuelveError(string? origen, string textoEsperado)
    {
        var resultado = PedidoValidator.Validar(CrearDtoValido(origen: origen));

        Assert.False(resultado.EsValido);
        Assert.Contains(resultado.Errores, e => e.Contains("'origen'") && e.Contains(textoEsperado));
    }

    [Fact]
    public void Validar_OrigenYDestinoSuperanMaximo_DevuelveErrores()
    {
        var largo = new string('a', 251);
        var resultado = PedidoValidator.Validar(CrearDtoValido(origen: largo, destino: new string('b', 251)));

        Assert.False(resultado.EsValido);
        Assert.Contains(resultado.Errores, e => e.Contains("'origen'") && e.Contains("250"));
        Assert.Contains(resultado.Errores, e => e.Contains("'destino'") && e.Contains("250"));
    }

    [Fact]
    public void Validar_LimitesExactosOrigenYDestino_EsValido()
    {
        var resultado = PedidoValidator.Validar(CrearDtoValido(
            origen: new string('a', 3),
            destino: new string('b', 250)));

        Assert.True(resultado.EsValido);
        Assert.Empty(resultado.Errores);
    }

    [Theory]
    [InlineData(null, "obligatorio")]
    [InlineData("", "obligatorio")]
    [InlineData("xy", "al menos 3")]
    public void Validar_DestinoInvalido_DevuelveError(string? destino, string textoEsperado)
    {
        var resultado = PedidoValidator.Validar(CrearDtoValido(destino: destino));

        Assert.False(resultado.EsValido);
        Assert.Contains(resultado.Errores, e => e.Contains("'destino'") && e.Contains(textoEsperado));
    }

    [Fact]
    public void Validar_OrigenYDestinoIgualesIgnorandoCaseYEspacios_DevuelveError()
    {
        var resultado = PedidoValidator.Validar(CrearDtoValido(
            origen: "  Av Colon 100 ",
            destino: "av colon 100"));

        Assert.False(resultado.EsValido);
        Assert.Contains(resultado.Errores, e => e.Contains("no pueden ser iguales"));
    }

    [Fact]
    public void Validar_MontoNegativo_DevuelveError()
    {
        var resultado = PedidoValidator.Validar(CrearDtoValido(montoCobro: -0.01m));

        Assert.False(resultado.EsValido);
        Assert.Contains(resultado.Errores, e => e.Contains("montoCobro"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    public void Validar_MontoNuloOCero_EsValido(int? monto)
    {
        var resultado = PedidoValidator.Validar(CrearDtoValido(montoCobro: monto));

        Assert.True(resultado.EsValido);
    }

    [Theory]
    [InlineData("Efectivo")]
    [InlineData("1")]
    [InlineData("0")]
    public void Validar_QuienPagaInvalidoONumerico_DevuelveError(string quienPaga)
    {
        var resultado = PedidoValidator.Validar(CrearDtoValido(quienPaga: quienPaga));

        Assert.False(resultado.EsValido);
        Assert.Contains(resultado.Errores, e => e.Contains("quienPaga"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("noespecificado")]
    [InlineData("Remitente")]
    [InlineData("DESTINATARIO")]
    public void Validar_QuienPagaPermitido_EsValido(string? quienPaga)
    {
        var resultado = PedidoValidator.Validar(CrearDtoValido(quienPaga: quienPaga));

        Assert.True(resultado.EsValido);
    }

    [Fact]
    public void Validar_MultiplesErrores_LosAcumulaTodos()
    {
        var resultado = PedidoValidator.Validar(CrearDtoValido(
            origen: " ",
            destino: "",
            quienPaga: "Otro",
            montoCobro: -10m));

        Assert.False(resultado.EsValido);
        Assert.Equal(4, resultado.Errores.Count);
    }
}