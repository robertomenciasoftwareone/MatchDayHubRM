using MatchDayHub.Domain.Entities;
using MatchDayHub.Infrastructure.Persistence;
using Xunit;

namespace MatchDayHub.Tests.Infrastructure.Persistence;

public class InMemoryFootballPlayerRepositoryTests
{
    private readonly InMemoryFootballPlayerRepository _repository = new();

    [Fact]
    public async Task CreateAsync_WithValidPlayer_ShouldReturnId()
    {
        // Arrange
        var player = new FootballPlayer
        {
            Name = "Cristiano Ronaldo",
            ShirtNumber = 7,
            Position = "Forward",
            Popularity = 10
        };

        // Act
        var id = await _repository.CreateAsync(player);

        // Assert
        Assert.True(id > 0);
        Assert.Equal(1, id);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ShouldReturnPlayer()
    {
        // Arrange
        var player = new FootballPlayer
        {
            Name = "Cristiano Ronaldo",
            ShirtNumber = 7,
            Position = "Forward",
            Popularity = 10
        };
        var id = await _repository.CreateAsync(player);

        // Act
        var result = await _repository.GetByIdAsync(id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(id, result.Id);
        Assert.Equal("Cristiano Ronaldo", result.Name);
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
    public async Task GetAllAsync_WithMultiplePlayers_ShouldReturnAll()
    {
        // Arrange
        var player1 = new FootballPlayer { Name = "Cristiano", ShirtNumber = 7, Position = "Forward", Popularity = 10 };
        var player2 = new FootballPlayer { Name = "Messi", ShirtNumber = 10, Position = "Forward", Popularity = 10 };

        await _repository.CreateAsync(player1);
        await _repository.CreateAsync(player2);

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task UpdateAsync_WithValidPlayer_ShouldUpdateData()
    {
        // Arrange
        var player = new FootballPlayer
        {
            Name = "Cristiano Ronaldo",
            ShirtNumber = 7,
            Position = "Forward",
            Popularity = 10
        };
        var id = await _repository.CreateAsync(player);

        var updatedPlayer = new FootballPlayer
        {
            Id = id,
            Name = "Cristiano Ronaldo",
            ShirtNumber = 7,
            Position = "Forward",
            Popularity = 9
        };

        // Act
        await _repository.UpdateAsync(updatedPlayer);
        var result = await _repository.GetByIdAsync(id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(9, result.Popularity);
    }

    [Fact]
    public async Task DeleteAsync_WithValidId_ShouldRemovePlayer()
    {
        // Arrange
        var player = new FootballPlayer
        {
            Name = "Cristiano Ronaldo",
            ShirtNumber = 7,
            Position = "Forward",
            Popularity = 10
        };
        var id = await _repository.CreateAsync(player);

        // Act
        await _repository.DeleteAsync(id);
        var result = await _repository.GetByIdAsync(id);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_MultipleNPlayers_ShouldIncrementId()
    {
        // Arrange
        var player1 = new FootballPlayer { Name = "Player 1", ShirtNumber = 1, Position = "Forward", Popularity = 5 };
        var player2 = new FootballPlayer { Name = "Player 2", ShirtNumber = 2, Position = "Midfielder", Popularity = 6 };

        // Act
        var id1 = await _repository.CreateAsync(player1);
        var id2 = await _repository.CreateAsync(player2);

        // Assert
        Assert.Equal(1, id1);
        Assert.Equal(2, id2);
    }

    [Fact]
    public async Task GetAllAsync_WithNoPlayers_ShouldReturnEmpty()
    {
        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }
}
