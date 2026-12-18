namespace LogisticaIA.Api.Services;

public interface IIaExtractionService
{
    Task<string> ExtraerJsonPedidoAsync(string textoCrudo, CancellationToken cancellationToken = default);
}