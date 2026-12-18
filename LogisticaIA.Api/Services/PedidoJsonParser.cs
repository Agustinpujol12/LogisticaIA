using System.Text.Json;
using System.Text.Json.Serialization;
using LogisticaIA.Api.DTOs;
using LogisticaIA.Api.Entities;
using LogisticaIA.Api.Exceptions;

namespace LogisticaIA.Api.Services;

public static class PedidoJsonParser
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString
    };

    public static PedidoExtraidoDto Parsear(string jsonExtraido)
    {
        if (string.IsNullOrWhiteSpace(jsonExtraido))
        {
            throw new ExternalServiceException("La respuesta de la IA llegó vacía.");
        }

        PedidoExtraidoDto? dto;
        try
        {
            dto = JsonSerializer.Deserialize<PedidoExtraidoDto>(jsonExtraido, JsonOptions);
        }
        catch (JsonException ex)
        {
            throw new ExternalServiceException("La respuesta de la IA no tiene un JSON válido para el esquema de pedido.", ex);
        }

        return dto ?? throw new ExternalServiceException("No se pudo deserializar el pedido: el JSON recibido es nulo.");
    }

    public static ResponsablePago ParsearResponsablePago(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            return ResponsablePago.NoEspecificado;
        }

        var limpio = valor.Trim();
        if (Enum.TryParse<ResponsablePago>(limpio, ignoreCase: true, out var resultado)
            && Enum.IsDefined(resultado)
            && !long.TryParse(limpio, out _))
        {
            return resultado;
        }

        return ResponsablePago.NoEspecificado;
    }
}