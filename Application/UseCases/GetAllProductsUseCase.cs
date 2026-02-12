namespace MatchDayHub.Application.UseCases;

using MatchDayHub.Domain.Entities;
using MatchDayHub.Domain.Ports;

/// <summary>
/// Caso de uso para obtener todos los productos
/// </summary>
public class GetAllProductsUseCase
{
    private readonly IProductRepository _repository;

    public GetAllProductsUseCase(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Product>> ExecuteAsync()
    {
        return await _repository.GetAllAsync();
    }
}
