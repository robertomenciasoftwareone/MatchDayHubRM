namespace MatchDayHub.Application.UseCases;

using MatchDayHub.Domain.Ports;

/// <summary>
/// Caso de uso para eliminar un producto
/// </summary>
public class DeleteProductUseCase
{
    private readonly IProductRepository _repository;

    public DeleteProductUseCase(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }
}
