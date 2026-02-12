namespace MatchDayHub.Application.UseCases;

using MatchDayHub.Domain.Entities;
using MatchDayHub.Domain.Ports;

/// <summary>
/// Caso de uso para obtener productos por ID de jugador
/// </summary>
public class GetProductsByPlayerIdUseCase
{
    private readonly IProductRepository _repository;

    public GetProductsByPlayerIdUseCase(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Product>> ExecuteAsync(int playerId)
    {
        return await _repository.GetByPlayerIdAsync(playerId);
    }
}
