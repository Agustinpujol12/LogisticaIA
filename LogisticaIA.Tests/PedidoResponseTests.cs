using LogisticaIA.Api.DTOs;
using LogisticaIA.Api.Entities;

namespace LogisticaIA.Tests;

public class PedidoResponseTests
{
    [Fact]
    public void FromEntity_MapeaTodosLosCamposYConvierteEnumsAString()
    {
        var id = Guid.NewGuid();
        var fecha = new DateTime(2026, 12, 28, 12, 0, 0, DateTimeKind.Utc);

        var pedido = new Pedido
        {
            Id = id,
            Origen = "Av. Colón 100",
            Destino = "Bv. San Juan 500",
            HorarioRetiro = "10:00",
            HorarioEntrega = "14:00",
            RemitenteNombre = "Ana",
            RemitenteTelefono = "3511111111",
            DestinatarioNombre = "Luis",
            DestinatarioTelefono = "3512222222",
            DescripcionPaquete = "Caja chica",
            QuienPaga = ResponsablePago.Destinatario,
            MontoCobro = 8500m,
            Observaciones = "Timbre B",
            Estado = EstadoPedido.EnCamino,
            TextoOriginal = "texto crudo",
            FechaCreacion = fecha
        };

        var response = PedidoResponse.FromEntity(pedido);

        Assert.Equal(id, response.Id);
        Assert.Equal("Av. Colón 100", response.Origen);
        Assert.Equal("Bv. San Juan 500", response.Destino);
        Assert.Equal("10:00", response.HorarioRetiro);
        Assert.Equal("14:00", response.HorarioEntrega);
        Assert.Equal("Ana", response.RemitenteNombre);
        Assert.Equal("3511111111", response.RemitenteTelefono);
        Assert.Equal("Luis", response.DestinatarioNombre);
        Assert.Equal("3512222222", response.DestinatarioTelefono);
        Assert.Equal("Caja chica", response.DescripcionPaquete);
        Assert.Equal("Destinatario", response.QuienPaga);
        Assert.Equal(8500m, response.MontoCobro);
        Assert.Equal("Timbre B", response.Observaciones);
        Assert.Equal("EnCamino", response.Estado);
        Assert.Equal(fecha, response.FechaCreacion);
    }
}