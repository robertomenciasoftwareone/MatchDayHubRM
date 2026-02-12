using MatchDayHub.Domain.Entities;
using Xunit;

namespace MatchDayHub.Tests.Domain.Entities;

public class EntityTests
{
    [Fact]
    public void Match_ShouldCreateWithValidData()
    {
        // Arrange & Act
        var match = new Match
        {
            Id = 1,
            HomeTeam = "Real Madrid",
            AwayTeam = "Barcelona",
            Date = DateTime.UtcNow.AddDays(7),
            Stadium = "Santiago Bernabéu",
            HomeGoals = 2,
            AwayGoals = 1
        };

        // Assert
        Assert.Equal(1, match.Id);
        Assert.Equal("Real Madrid", match.HomeTeam);
        Assert.Equal("Barcelona", match.AwayTeam);
        Assert.Equal("Santiago Bernabéu", match.Stadium);
        Assert.Equal(2, match.HomeGoals);
        Assert.Equal(1, match.AwayGoals);
    }

    [Fact]
    public void FootballPlayer_ShouldCreateWithValidData()
    {
        // Arrange & Act
        var player = new FootballPlayer
        {
            Id = 1,
            Name = "Cristiano Ronaldo",
            ShirtNumber = 7,
            Position = "Forward",
            Popularity = 10
        };

        // Assert
        Assert.Equal(1, player.Id);
        Assert.Equal("Cristiano Ronaldo", player.Name);
        Assert.Equal(7, player.ShirtNumber);
        Assert.Equal("Forward", player.Position);
        Assert.Equal(10, player.Popularity);
    }

    [Fact]
    public void Product_ShouldCreateWithValidData()
    {
        // Arrange & Act
        var product = new Product
        {
            Id = 1,
            Name = "Camiseta CR7",
            Price = 99.99m,
            FootballPlayerId = 1
        };

        // Assert
        Assert.Equal(1, product.Id);
        Assert.Equal("Camiseta CR7", product.Name);
        Assert.Equal(99.99m, product.Price);
        Assert.Equal(1, product.FootballPlayerId);
    }

    [Fact]
    public void Match_ShouldUpdateGoals()
    {
        // Arrange
        var match = new Match
        {
            HomeTeam = "Team A",
            AwayTeam = "Team B",
            Date = DateTime.UtcNow.AddDays(1),
            Stadium = "Stadium",
            HomeGoals = 0,
            AwayGoals = 0
        };

        // Act
        match.HomeGoals = 2;
        match.AwayGoals = 1;

        // Assert
        Assert.Equal(2, match.HomeGoals);
        Assert.Equal(1, match.AwayGoals);
    }

    [Fact]
    public void FootballPlayer_ShouldUpdatePopularity()
    {
        // Arrange
        var player = new FootballPlayer
        {
            Name = "Player",
            ShirtNumber = 1,
            Position = "Forward",
            Popularity = 5
        };

        // Act
        player.Popularity = 8;

        // Assert
        Assert.Equal(8, player.Popularity);
    }

    [Fact]
    public void Product_ShouldUpdatePrice()
    {
        // Arrange
        var product = new Product
        {
            Name = "Product",
            Price = 100m,
            FootballPlayerId = 1
        };

        // Act
        product.Price = 89.99m;

        // Assert
        Assert.Equal(89.99m, product.Price);
    }

    [Fact]
    public void Product_ShouldAssociateWithPlayer()
    {
        // Arrange
        var player = new FootballPlayer
        {
            Id = 1,
            Name = "Cristiano",
            ShirtNumber = 7,
            Position = "Forward",
            Popularity = 10
        };

        var product = new Product
        {
            Id = 1,
            Name = "Camiseta",
            Price = 99.99m,
            FootballPlayerId = player.Id
        };

        // Act
        product.FootballPlayer = player;

        // Assert
        Assert.NotNull(product.FootballPlayer);
        Assert.Equal("Cristiano", product.FootballPlayer.Name);
        Assert.Equal(1, product.FootballPlayerId);
    }
}
