namespace MatchDayHub.Application.UseCases;

using MatchDayHub.Domain.Entities;
using MatchDayHub.Domain.Ports;

/// <summary>
/// Caso de uso para crear un nuevo producto
/// </summary>
public class CreateProductUseCase
{
    private readonly IProductRepository _repository;

    public CreateProductUseCase(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> ExecuteAsync(Product product)
    {
        return await _repository.CreateAsync(product);
    }
}
