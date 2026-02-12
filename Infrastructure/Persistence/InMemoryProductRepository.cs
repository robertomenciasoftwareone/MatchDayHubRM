namespace MatchDayHub.Infrastructure.Persistence;

using MatchDayHub.Domain.Entities;
using MatchDayHub.Domain.Ports;

/// <summary>
/// Repositorio en memoria para Product
/// </summary>
public class InMemoryProductRepository : IProductRepository
{
    private readonly List<Product> _products = new();
    private readonly IFootballPlayerRepository _playerRepository;
    private int _nextId = 1;

    public InMemoryProductRepository(IFootballPlayerRepository playerRepository)
    {
        _playerRepository = playerRepository;
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product != null)
        {
            product.FootballPlayer = await _playerRepository.GetByIdAsync(product.FootballPlayerId);
        }
        return product;
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        var products = _products.AsEnumerable().ToList();
        foreach (var product in products)
        {
            product.FootballPlayer = await _playerRepository.GetByIdAsync(product.FootballPlayerId);
        }
        return products;
    }

    public async Task<IEnumerable<Product>> GetByPlayerIdAsync(int playerId)
    {
        var products = _products.Where(p => p.FootballPlayerId == playerId).ToList();
        foreach (var product in products)
        {
            product.FootballPlayer = await _playerRepository.GetByIdAsync(product.FootballPlayerId);
        }
        return products;
    }

    public Task<int> CreateAsync(Product product)
    {
        product.Id = _nextId++;
        _products.Add(product);
        return Task.FromResult(product.Id);
    }

    public Task UpdateAsync(Product product)
    {
        var existingProduct = _products.FirstOrDefault(p => p.Id == product.Id);
        if (existingProduct != null)
        {
            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
            existingProduct.FootballPlayerId = product.FootballPlayerId;
        }
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product != null)
        {
            _products.Remove(product);
        }
        return Task.CompletedTask;
    }
}
