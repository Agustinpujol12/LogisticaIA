using LogisticaIA.Api.Entities;

namespace LogisticaIA.Api.DTOs;

public record PedidoResponse(
    Guid Id,
    string Origen,
    string Destino,
    string? HorarioRetiro,
    string? HorarioEntrega,
    string? RemitenteNombre,
    string? RemitenteTelefono,
    string? DestinatarioNombre,
    string? DestinatarioTelefono,
    string? DescripcionPaquete,
    string QuienPaga,
    decimal? MontoCobro,
    string? Observaciones,
    string Estado,
    DateTime FechaCreacion
)
{
    public static PedidoResponse FromEntity(Pedido p) => new(
        p.Id,
        p.Origen,
        p.Destino,
        p.HorarioRetiro,
        p.HorarioEntrega,
        p.RemitenteNombre,
        p.RemitenteTelefono,
        p.DestinatarioNombre,
        p.DestinatarioTelefono,
        p.DescripcionPaquete,
        p.QuienPaga.ToString(),
        p.MontoCobro,
        p.Observaciones,
        p.Estado.ToString(),
        p.FechaCreacion
    );
}