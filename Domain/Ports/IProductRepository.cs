namespace MatchDayHub.Domain.Ports;

using MatchDayHub.Domain.Entities;

/// <summary>
/// Puerto para las operaciones de persistencia de productos
/// </summary>
public interface IProductRepository
{
    Task<Product?> GetByIdAsync(int id);
    Task<IEnumerable<Product>> GetAllAsync();
    Task<IEnumerable<Product>> GetByPlayerIdAsync(int playerId);
    Task<int> CreateAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);
}
