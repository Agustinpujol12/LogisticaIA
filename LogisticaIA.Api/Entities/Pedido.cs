namespace LogisticaIA.Api.Entities;

public enum EstadoPedido
{
    Pendiente = 0,
    EnCamino = 1,
    Entregado = 2,
    Cancelado = 3
}

public class Pedido
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Origen { get; set; } = string.Empty;
    public string Destino { get; set; } = string.Empty;
    public string? HorarioLimite { get; set; }
    public decimal MontoCobro { get; set; }
    public string? Observaciones { get; set; }
    public EstadoPedido Estado { get; set; } = EstadoPedido.Pendiente;
    public string TextoOriginal { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
}