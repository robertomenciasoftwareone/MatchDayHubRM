using MatchDayHub.Application.DTOs;
using MatchDayHub.Application.Mappers;
using MatchDayHub.Domain.Entities;
using Xunit;

namespace MatchDayHub.Tests.Application.Mappers;

public class MatchMapperTests
{
    [Fact]
    public void ToDomainEntity_WithValidDto_ShouldReturnMatch()
    {
        // Arrange
        var date = DateTime.UtcNow.AddDays(7);
        var dto = new CreateMatchDto("Real Madrid", "Barcelona", date, "Santiago Bernabéu", 2, 1);

        // Act
        var match = MatchMapper.ToDomainEntity(dto);

        // Assert
        Assert.NotNull(match);
        Assert.Equal("Real Madrid", match.HomeTeam);
        Assert.Equal("Barcelona", match.AwayTeam);
        Assert.Equal(date, match.Date);
        Assert.Equal("Santiago Bernabéu", match.Stadium);
        Assert.Equal(2, match.HomeGoals);
        Assert.Equal(1, match.AwayGoals);
    }

    [Fact]
    public void ToResponseDto_WithValidEntity_ShouldReturnResponseDto()
    {
        // Arrange
        var date = DateTime.UtcNow.AddDays(7);
        var match = new Match
        {
            Id = 1,
            HomeTeam = "Real Madrid",
            AwayTeam = "Barcelona",
            Date = date,
            Stadium = "Santiago Bernabéu",
            HomeGoals = 2,
            AwayGoals = 1
        };

        // Act
        var response = MatchMapper.ToResponseDto(match);

        // Assert
        Assert.NotNull(response);
        Assert.Equal(1, response.Id);
        Assert.Equal("Real Madrid", response.HomeTeam);
        Assert.Equal("Barcelona", response.AwayTeam);
        Assert.Equal(date, response.Date);
        Assert.Equal("Santiago Bernabéu", response.Stadium);
        Assert.Equal(2, response.HomeGoals);
        Assert.Equal(1, response.AwayGoals);
    }

    [Fact]
    public void BidirectionalMapping_ShouldPreserveData()
    {
        // Arrange
        var originalDto = new CreateMatchDto("Real Madrid", "Barcelona", DateTime.UtcNow.AddDays(7), "Santiago Bernabéu", 3, 2);

        // Act
        var entity = MatchMapper.ToDomainEntity(originalDto);
        entity.Id = 1;
        var responseDto = MatchMapper.ToResponseDto(entity);

        // Assert
        Assert.Equal(originalDto.HomeTeam, responseDto.HomeTeam);
        Assert.Equal(originalDto.AwayTeam, responseDto.AwayTeam);
        Assert.Equal(originalDto.Stadium, responseDto.Stadium);
        Assert.Equal(originalDto.HomeGoals, responseDto.HomeGoals);
        Assert.Equal(originalDto.AwayGoals, responseDto.AwayGoals);
    }
}
