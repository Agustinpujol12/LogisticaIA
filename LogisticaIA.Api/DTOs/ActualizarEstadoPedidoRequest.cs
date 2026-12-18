using System.ComponentModel.DataAnnotations;

namespace LogisticaIA.Api.DTOs;

public record ActualizarEstadoPedidoRequest(
    [Required(ErrorMessage = "El nuevo estado es obligatorio.")]
    string Estado
);