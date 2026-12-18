using LogisticaIA.Api.DTOs;
using LogisticaIA.Api.Entities;

namespace LogisticaIA.Api.Services;

public record ResultadoValidacionPedido(
    bool EsValido,
    IReadOnlyList<string> Errores
);

public static class PedidoValidator
{
    private const int MinLongitudDireccion = 3;
    private const int MaxLongitudDireccion = 250;

    public static ResultadoValidacionPedido Validar(PedidoExtraidoDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var errores = new List<string>();

        var origen = dto.Origen?.Trim();
        var destino = dto.Destino?.Trim();

        if (string.IsNullOrWhiteSpace(origen))
        {
            errores.Add("El campo 'origen' es obligatorio.");
        }
        else if (origen.Length < MinLongitudDireccion)
        {
            errores.Add($"El campo 'origen' debe tener al menos {MinLongitudDireccion} caracteres.");
        }
        else if (origen.Length > MaxLongitudDireccion)
        {
            errores.Add($"El campo 'origen' no puede superar los {MaxLongitudDireccion} caracteres.");
        }

        if (string.IsNullOrWhiteSpace(destino))
        {
            errores.Add("El campo 'destino' es obligatorio.");
        }
        else if (destino.Length < MinLongitudDireccion)
        {
            errores.Add($"El campo 'destino' debe tener al menos {MinLongitudDireccion} caracteres.");
        }
        else if (destino.Length > MaxLongitudDireccion)
        {
            errores.Add($"El campo 'destino' no puede superar los {MaxLongitudDireccion} caracteres.");
        }

        if (!string.IsNullOrWhiteSpace(origen)
            && !string.IsNullOrWhiteSpace(destino)
            && string.Equals(origen, destino, StringComparison.OrdinalIgnoreCase))
        {
            errores.Add("El 'origen' y el 'destino' no pueden ser iguales.");
        }

        if (dto.MontoCobro.HasValue && dto.MontoCobro.Value < 0)
        {
            errores.Add("El campo 'montoCobro' no puede ser negativo.");
        }

        if (!string.IsNullOrWhiteSpace(dto.QuienPaga)
            && PedidoJsonParser.ParsearResponsablePago(dto.QuienPaga) == ResponsablePago.NoEspecificado
            && !string.Equals(dto.QuienPaga.Trim(), nameof(ResponsablePago.NoEspecificado), StringComparison.OrdinalIgnoreCase))
        {
            errores.Add($"El valor de 'quienPaga' ('{dto.QuienPaga.Trim()}') no es válido.");
        }

        return new ResultadoValidacionPedido(errores.Count == 0, errores);
    }
}