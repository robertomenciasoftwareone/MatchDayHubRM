using MatchDayHub.Domain.Entities;
using MatchDayHub.Infrastructure.Persistence;
using Xunit;

namespace MatchDayHub.Tests.Infrastructure.Persistence;

public class InMemoryMatchRepositoryTests
{
    private readonly InMemoryMatchRepository _repository = new();

    [Fact]
    public async Task CreateAsync_WithValidMatch_ShouldReturnId()
    {
        // Arrange
        var match = new Match
        {
            HomeTeam = "Real Madrid",
            AwayTeam = "Barcelona",
            Date = DateTime.UtcNow.AddDays(7),
            Stadium = "Santiago Bernabéu",
            HomeGoals = 0,
            AwayGoals = 0
        };

        // Act
        var id = await _repository.CreateAsync(match);

        // Assert
        Assert.True(id > 0);
        Assert.Equal(1, id);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ShouldReturnMatch()
    {
        // Arrange
        var match = new Match
        {
            HomeTeam = "Real Madrid",
            AwayTeam = "Barcelona",
            Date = DateTime.UtcNow.AddDays(7),
            Stadium = "Santiago Bernabéu",
            HomeGoals = 0,
            AwayGoals = 0
        };
        var id = await _repository.CreateAsync(match);

        // Act
        var result = await _repository.GetByIdAsync(id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(id, result.Id);
        Assert.Equal("Real Madrid", result.HomeTeam);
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
    public async Task GetAllAsync_WithMultipleMatches_ShouldReturnAll()
    {
        // Arrange
        var match1 = new Match { HomeTeam = "Real Madrid", AwayTeam = "Barcelona", Date = DateTime.UtcNow.AddDays(7), Stadium = "Santiago Bernabéu", HomeGoals = 0, AwayGoals = 0 };
        var match2 = new Match { HomeTeam = "Manchester", AwayTeam = "Liverpool", Date = DateTime.UtcNow.AddDays(14), Stadium = "Old Trafford", HomeGoals = 0, AwayGoals = 0 };

        await _repository.CreateAsync(match1);
        await _repository.CreateAsync(match2);

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task UpdateAsync_WithValidMatch_ShouldUpdateData()
    {
        // Arrange
        var match = new Match
        {
            HomeTeam = "Real Madrid",
            AwayTeam = "Barcelona",
            Date = DateTime.UtcNow.AddDays(7),
            Stadium = "Santiago Bernabéu",
            HomeGoals = 0,
            AwayGoals = 0
        };
        var id = await _repository.CreateAsync(match);

        var updatedMatch = new Match
        {
            Id = id,
            HomeTeam = "Real Madrid",
            AwayTeam = "Barcelona",
            Date = DateTime.UtcNow.AddDays(7),
            Stadium = "Santiago Bernabéu",
            HomeGoals = 2,
            AwayGoals = 1
        };

        // Act
        await _repository.UpdateAsync(updatedMatch);
        var result = await _repository.GetByIdAsync(id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.HomeGoals);
        Assert.Equal(1, result.AwayGoals);
    }

    [Fact]
    public async Task DeleteAsync_WithValidId_ShouldRemoveMatch()
    {
        // Arrange
        var match = new Match
        {
            HomeTeam = "Real Madrid",
            AwayTeam = "Barcelona",
            Date = DateTime.UtcNow.AddDays(7),
            Stadium = "Santiago Bernabéu",
            HomeGoals = 0,
            AwayGoals = 0
        };
        var id = await _repository.CreateAsync(match);

        // Act
        await _repository.DeleteAsync(id);
        var result = await _repository.GetByIdAsync(id);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_MultipleMatches_ShouldIncrementId()
    {
        // Arrange
        var match1 = new Match { HomeTeam = "Team A", AwayTeam = "Team B", Date = DateTime.UtcNow.AddDays(1), Stadium = "Stadium", HomeGoals = 0, AwayGoals = 0 };
        var match2 = new Match { HomeTeam = "Team C", AwayTeam = "Team D", Date = DateTime.UtcNow.AddDays(2), Stadium = "Stadium", HomeGoals = 0, AwayGoals = 0 };

        // Act
        var id1 = await _repository.CreateAsync(match1);
        var id2 = await _repository.CreateAsync(match2);

        // Assert
        Assert.Equal(1, id1);
        Assert.Equal(2, id2);
    }
}
