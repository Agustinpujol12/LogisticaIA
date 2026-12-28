using System.ComponentModel.DataAnnotations;

namespace LogisticaIA.Api.DTOs;

public record IngestarPedidoRequest(
    [Required(ErrorMessage = "El texto del pedido es obligatorio.")]
    [MinLength(5, ErrorMessage = "El texto es demasiado corto para procesar un pedido.")]
    string TextoCrudo
) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!string.IsNullOrWhiteSpace(TextoCrudo) && TextoCrudo.Trim().Length < 5)
        {
            yield return new ValidationResult(
                "El texto debe tener al menos 5 caracteres útiles.",
                [nameof(TextoCrudo)]);
        }
    }
}