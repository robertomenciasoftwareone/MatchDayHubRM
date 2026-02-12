using MatchDayHub.Domain.Entities;
using MatchDayHub.Infrastructure.Persistence;
using Xunit;

namespace MatchDayHub.Tests.Infrastructure.Persistence;

public class InMemoryProductRepositoryTests
{
    private readonly InMemoryFootballPlayerRepository _playerRepository = new();
    private readonly InMemoryProductRepository _repository;

    public InMemoryProductRepositoryTests()
    {
        _repository = new InMemoryProductRepository(_playerRepository);
    }

    [Fact]
    public async Task CreateAsync_WithValidProduct_ShouldReturnId()
    {
        // Arrange
        var product = new Product
        {
            Name = "Camiseta CR7",
            Price = 99.99m,
            FootballPlayerId = 1
        };

        // Act
        var id = await _repository.CreateAsync(product);

        // Assert
        Assert.True(id > 0);
        Assert.Equal(1, id);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ShouldReturnProduct()
    {
        // Arrange
        var product = new Product
        {
            Name = "Camiseta CR7",
            Price = 99.99m,
            FootballPlayerId = 1
        };
        var id = await _repository.CreateAsync(product);

        // Act
        var result = await _repository.GetByIdAsync(id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(id, result.Id);
        Assert.Equal("Camiseta CR7", result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_WithInvalidId_ShouldReturnNull()
    {
        // Act
        var result = await _repository.GetByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_WithMultipleProducts_ShouldReturnAll()
    {
        // Arrange
        var product1 = new Product { Name = "Camiseta 1", Price = 99.99m, FootballPlayerId = 1 };
        var product2 = new Product { Name = "Botas 1", Price = 149.99m, FootballPlayerId = 1 };

        await _repository.CreateAsync(product1);
        await _repository.CreateAsync(product2);

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetByPlayerIdAsync_WithValidPlayerId_ShouldReturnPlayerProducts()
    {
        // Arrange
        var product1 = new Product { Name = "Camiseta", Price = 99.99m, FootballPlayerId = 1 };
        var product2 = new Product { Name = "Botas", Price = 149.99m, FootballPlayerId = 1 };
        var product3 = new Product { Name = "Otro", Price = 50m, FootballPlayerId = 2 };

        await _repository.CreateAsync(product1);
        await _repository.CreateAsync(product2);
        await _repository.CreateAsync(product3);

        // Act
        var result = await _repository.GetByPlayerIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task UpdateAsync_WithValidProduct_ShouldUpdateData()
    {
        // Arrange
        var product = new Product
        {
            Name = "Camiseta CR7",
            Price = 99.99m,
            FootballPlayerId = 1
        };
        var id = await _repository.CreateAsync(product);

        var updatedProduct = new Product
        {
            Id = id,
            Name = "Camiseta CR7",
            Price = 89.99m,
            FootballPlayerId = 1
        };

        // Act
        await _repository.UpdateAsync(updatedProduct);
        var result = await _repository.GetByIdAsync(id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(89.99m, result.Price);
    }

    [Fact]
    public async Task DeleteAsync_WithValidId_ShouldRemoveProduct()
    {
        // Arrange
        var product = new Product
        {
            Name = "Camiseta",
            Price = 99.99m,
            FootballPlayerId = 1
        };
        var id = await _repository.CreateAsync(product);

        // Act
        await _repository.DeleteAsync(id);
        var result = await _repository.GetByIdAsync(id);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_MultipleProducts_ShouldIncrementId()
    {
        // Arrange
        var product1 = new Product { Name = "Product 1", Price = 10m, FootballPlayerId = 1 };
        var product2 = new Product { Name = "Product 2", Price = 20m, FootballPlayerId = 2 };

        // Act
        var id1 = await _repository.CreateAsync(product1);
        var id2 = await _repository.CreateAsync(product2);

        // Assert
        Assert.Equal(1, id1);
        Assert.Equal(2, id2);
    }

    [Fact]
    public async Task GetByPlayerIdAsync_WithInvalidPlayerId_ShouldReturnEmpty()
    {
        // Act
        var result = await _repository.GetByPlayerIdAsync(999);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }
}
