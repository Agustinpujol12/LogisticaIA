namespace LogisticaIA.Api.Entities;

public enum EstadoPedido
{
    Pendiente = 0,
    EnCamino = 1,
    Entregado = 2,
    Cancelado = 3
}

public enum ResponsablePago
{
    NoEspecificado = 0,
    Remitente = 1,
    Destinatario = 2
}

public class Pedido
{
    public Guid Id { get; set; } = Guid.NewGuid();

    // Ruta y horarios
    public string Origen { get; set; } = string.Empty;
    public string Destino { get; set; } = string.Empty;
    public string? HorarioRetiro { get; set; }
    public string? HorarioEntrega { get; set; }

    // Contactos
    public string? RemitenteNombre { get; set; }
    public string? RemitenteTelefono { get; set; }
    public string? DestinatarioNombre { get; set; }
    public string? DestinatarioTelefono { get; set; }

    // Carga y cobro
    public string? DescripcionPaquete { get; set; }
    public ResponsablePago QuienPaga { get; set; } = ResponsablePago.NoEspecificado;
    public decimal? MontoCobro { get; set; }
    public string? Observaciones { get; set; }

    // Control interno
    public EstadoPedido Estado { get; set; } = EstadoPedido.Pendiente;
    public string TextoOriginal { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
}