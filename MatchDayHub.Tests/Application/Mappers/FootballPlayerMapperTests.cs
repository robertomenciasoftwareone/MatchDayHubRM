using MatchDayHub.Application.DTOs;
using MatchDayHub.Application.Mappers;
using MatchDayHub.Domain.Entities;
using Xunit;

namespace MatchDayHub.Tests.Application.Mappers;

public class FootballPlayerMapperTests
{
    [Fact]
    public void ToDomainEntity_WithValidDto_ShouldReturnFootballPlayer()
    {
        // Arrange
        var dto = new CreateFootballPlayerDto("Cristiano Ronaldo", 7, "Forward", 10);

        // Act
        var player = FootballPlayerMapper.ToDomainEntity(dto);

        // Assert
        Assert.NotNull(player);
        Assert.Equal("Cristiano Ronaldo", player.Name);
        Assert.Equal(7, player.ShirtNumber);
        Assert.Equal("Forward", player.Position);
        Assert.Equal(10, player.Popularity);
    }

    [Fact]
    public void ToResponseDto_WithValidEntity_ShouldReturnResponseDto()
    {
        // Arrange
        var player = new FootballPlayer
        {
            Id = 1,
            Name = "Cristiano Ronaldo",
            ShirtNumber = 7,
            Position = "Forward",
            Popularity = 10
        };

        // Act
        var response = FootballPlayerMapper.ToResponseDto(player);

        // Assert
        Assert.NotNull(response);
        Assert.Equal(1, response.Id);
        Assert.Equal("Cristiano Ronaldo", response.Name);
        Assert.Equal(7, response.ShirtNumber);
        Assert.Equal("Forward", response.Position);
        Assert.Equal(10, response.Popularity);
    }

    [Fact]
    public void BidirectionalMapping_ShouldPreserveData()
    {
        // Arrange
        var originalDto = new CreateFootballPlayerDto("Lionel Messi", 10, "Forward", 10);

        // Act
        var entity = FootballPlayerMapper.ToDomainEntity(originalDto);
        entity.Id = 2;
        var responseDto = FootballPlayerMapper.ToResponseDto(entity);

        // Assert
        Assert.Equal(originalDto.Name, responseDto.Name);
        Assert.Equal(originalDto.ShirtNumber, responseDto.ShirtNumber);
        Assert.Equal(originalDto.Position, responseDto.Position);
        Assert.Equal(originalDto.Popularity, responseDto.Popularity);
    }

    [Theory]
    [InlineData(1, "Forward")]
    [InlineData(2, "Midfielder")]
    [InlineData(3, "Defender")]
    [InlineData(4, "Goalkeeper")]
    public void ToDomainEntity_WithDifferentPositions_ShouldMapCorrectly(int id, string position)
    {
        // Arrange
        var dto = new CreateFootballPlayerDto("Player Name", id, position, 5);

        // Act
        var player = FootballPlayerMapper.ToDomainEntity(dto);

        // Assert
        Assert.Equal(position, player.Position);
    }
}
