using System.ComponentModel.DataAnnotations;

namespace LogisticaIA.Api.DTOs;

public record IngestarPedidoRequest(
    [Required(ErrorMessage = "El texto del pedido es obligatorio.")]
    [MinLength(5, ErrorMessage = "El texto es demasiado corto para procesar un pedido.")]
    string TextoCrudo
);