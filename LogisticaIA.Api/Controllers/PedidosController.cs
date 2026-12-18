using LogisticaIA.Api.Data;
using LogisticaIA.Api.DTOs;
using LogisticaIA.Api.Entities;
using LogisticaIA.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LogisticaIA.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidosController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    private readonly IIaExtractionService _iaExtractionService;

    private static readonly Dictionary<EstadoPedido, EstadoPedido[]> TransicionesPermitidas = new()
    {
        [EstadoPedido.Pendiente] = [EstadoPedido.EnCamino, EstadoPedido.Cancelado],
        [EstadoPedido.EnCamino] = [EstadoPedido.Entregado, EstadoPedido.Cancelado],
        [EstadoPedido.Entregado] = [],
        [EstadoPedido.Cancelado] = []
    };

    public PedidosController(AppDbContext dbContext, IIaExtractionService iaExtractionService)
    {
        _dbContext = dbContext;
        _iaExtractionService = iaExtractionService;
    }

    [HttpPost("ingestar")]
    [ProducesResponseType(typeof(PedidoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<PedidoResponse>> Ingestar(
        [FromBody] IngestarPedidoRequest request,
        CancellationToken cancellationToken)
    {
        var textoLimpio = request.TextoCrudo.Trim();

        var jsonExtraido = await _iaExtractionService.ExtraerJsonPedidoAsync(textoLimpio, cancellationToken);
        var dto = PedidoJsonParser.Parsear(jsonExtraido);
        var validacion = PedidoValidator.Validar(dto);

        if (!validacion.EsValido)
        {
            return UnprocessableEntity(new
            {
                mensaje = "El pedido extraído no cumple las reglas de negocio.",
                errores = validacion.Errores
            });
        }

        var pedido = new Pedido
        {
            Origen = dto.Origen!.Trim(),
            Destino = dto.Destino!.Trim(),
            HorarioRetiro = NormalizarOpcional(dto.HorarioRetiro),
            HorarioEntrega = NormalizarOpcional(dto.HorarioEntrega),
            RemitenteNombre = NormalizarOpcional(dto.RemitenteNombre),
            RemitenteTelefono = NormalizarOpcional(dto.RemitenteTelefono),
            DestinatarioNombre = NormalizarOpcional(dto.DestinatarioNombre),
            DestinatarioTelefono = NormalizarOpcional(dto.DestinatarioTelefono),
            DescripcionPaquete = NormalizarOpcional(dto.DescripcionPaquete),
            QuienPaga = PedidoJsonParser.ParsearResponsablePago(dto.QuienPaga),
            MontoCobro = dto.MontoCobro,
            Observaciones = NormalizarOpcional(dto.Observaciones),
            Estado = EstadoPedido.Pendiente,
            TextoOriginal = textoLimpio,
            FechaCreacion = DateTime.UtcNow
        };

        _dbContext.Pedidos.Add(pedido);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = pedido.Id },
            PedidoResponse.FromEntity(pedido));
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PedidoResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<PedidoResponse>>> Listar(
        [FromQuery] string? estado = null,
        [FromQuery] string? buscar = null,
        [FromQuery] DateOnly? desde = null,
        [FromQuery] DateOnly? hasta = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        if (page < 1)
        {
            return BadRequest(new { mensaje = "El parámetro 'page' debe ser mayor o igual a 1." });
        }

        if (pageSize is < 1 or > 100)
        {
            return BadRequest(new { mensaje = "El parámetro 'pageSize' debe estar entre 1 y 100." });
        }

        if (desde.HasValue && hasta.HasValue && desde.Value > hasta.Value)
        {
            return BadRequest(new { mensaje = "La fecha 'desde' no puede ser posterior a 'hasta'." });
        }

        var query = _dbContext.Pedidos.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(estado))
        {
            if (!TryParseEstado(estado, out var estadoFiltro))
            {
                return BadRequest(new
                {
                    mensaje = $"Estado inválido: '{estado.Trim()}'. Valores permitidos: {string.Join(", ", Enum.GetNames<EstadoPedido>())}."
                });
            }

            query = query.Where(p => p.Estado == estadoFiltro);
        }

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var termino = buscar.Trim().ToLower();
            query = query.Where(p =>
                p.Origen.ToLower().Contains(termino) ||
                p.Destino.ToLower().Contains(termino) ||
                (p.RemitenteNombre != null && p.RemitenteNombre.ToLower().Contains(termino)) ||
                (p.DestinatarioNombre != null && p.DestinatarioNombre.ToLower().Contains(termino)));
        }

        if (desde.HasValue)
        {
            var desdeUtc = desde.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(p => p.FechaCreacion >= desdeUtc);
        }

        if (hasta.HasValue && hasta.Value < DateOnly.MaxValue)
        {
            var hastaExclusivoUtc = hasta.Value.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(p => p.FechaCreacion < hastaExclusivoUtc);
        }

        var pedidos = await query
            .OrderByDescending(p => p.FechaCreacion)
            .ThenByDescending(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => PedidoResponse.FromEntity(p))
            .ToListAsync(cancellationToken);

        return Ok(pedidos);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PedidoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PedidoResponse>> ObtenerPorId(Guid id, CancellationToken cancellationToken)
    {
        var pedido = await _dbContext.Pedidos
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (pedido is null)
        {
            return NotFound(new { mensaje = $"No existe un pedido con id '{id}'." });
        }

        return Ok(PedidoResponse.FromEntity(pedido));
    }

    [HttpPatch("{id:guid}/estado")]
    [ProducesResponseType(typeof(PedidoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PedidoResponse>> ActualizarEstado(
        Guid id,
        [FromBody] ActualizarEstadoPedidoRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryParseEstado(request.Estado, out var nuevoEstado))
        {
            return BadRequest(new
            {
                mensaje = $"Estado inválido: '{request.Estado.Trim()}'. Valores permitidos: {string.Join(", ", Enum.GetNames<EstadoPedido>())}."
            });
        }

        var pedido = await _dbContext.Pedidos.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (pedido is null)
        {
            return NotFound(new { mensaje = $"No existe un pedido con id '{id}'." });
        }

        if (pedido.Estado == nuevoEstado)
        {
            return Ok(PedidoResponse.FromEntity(pedido));
        }

        if (!TransicionesPermitidas[pedido.Estado].Contains(nuevoEstado))
        {
            return Conflict(new
            {
                mensaje = $"No se puede cambiar el estado de '{pedido.Estado}' a '{nuevoEstado}'."
            });
        }

        pedido.Estado = nuevoEstado;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Ok(PedidoResponse.FromEntity(pedido));
    }

    private static string? NormalizarOpcional(string? valor)
    {
        var limpio = valor?.Trim();
        return string.IsNullOrEmpty(limpio) ? null : limpio;
    }

    private static bool TryParseEstado(string valor, out EstadoPedido estado)
    {
        var limpio = valor.Trim();
        if (Enum.TryParse(limpio, ignoreCase: true, out estado)
            && Enum.IsDefined(estado)
            && !long.TryParse(limpio, out _))
        {
            return true;
        }

        estado = default;
        return false;
    }
}