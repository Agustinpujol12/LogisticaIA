namespace LogisticaIA.Api.DTOs;

public record PedidoExtraidoDto(
    string? Origen,
    string? Destino,
    string? HorarioRetiro,
    string? HorarioEntrega,
    string? RemitenteNombre,
    string? RemitenteTelefono,
    string? DestinatarioNombre,
    string? DestinatarioTelefono,
    string? DescripcionPaquete,
    string? QuienPaga,
    decimal? MontoCobro,
    string? Observaciones
);