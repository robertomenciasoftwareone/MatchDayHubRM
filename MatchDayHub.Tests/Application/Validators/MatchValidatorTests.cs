using MatchDayHub.Application.DTOs;
using MatchDayHub.Application.Validators;
using Xunit;

namespace MatchDayHub.Tests.Application.Validators;

public class MatchValidatorTests
{
    [Fact]
    public void ValidateCreateMatch_WithValidData_ShouldReturnTrue()
    {
        // Arrange
        var dto = new CreateMatchDto(
            "Real Madrid",
            "Barcelona",
            DateTime.UtcNow.AddDays(7),
            "Santiago Bernabéu",
            0,
            0
        );

        // Act
        var (isValid, error) = MatchValidator.ValidateCreateMatch(dto);

        // Assert
        Assert.True(isValid);
        Assert.Empty(error);
    }

    [Fact]
    public void ValidateCreateMatch_WithNullHomeTeam_ShouldReturnFalse()
    {
        // Arrange
        var dto = new CreateMatchDto(
            null!,
            "Barcelona",
            DateTime.UtcNow.AddDays(7),
            "Stadium",
            0,
            0
        );

        // Act
        var (isValid, error) = MatchValidator.ValidateCreateMatch(dto);

        // Assert
        Assert.False(isValid);
        Assert.Contains("HomeTeam", error);
    }

    [Fact]
    public void ValidateCreateMatch_WithEqualTeams_ShouldReturnFalse()
    {
        // Arrange
        var dto = new CreateMatchDto(
            "Real Madrid",
            "Real Madrid",
            DateTime.UtcNow.AddDays(7),
            "Stadium",
            0,
            0
        );

        // Act
        var (isValid, error) = MatchValidator.ValidateCreateMatch(dto);

        // Assert
        Assert.False(isValid);
        Assert.Contains("iguales", error);
    }

    [Fact]
    public void ValidateCreateMatch_WithPastDate_ShouldReturnFalse()
    {
        // Arrange
        var dto = new CreateMatchDto(
            "Real Madrid",
            "Barcelona",
            DateTime.UtcNow.AddDays(-1),
            "Stadium",
            0,
            0
        );

        // Act
        var (isValid, error) = MatchValidator.ValidateCreateMatch(dto);

        // Assert
        Assert.False(isValid);
        Assert.Contains("pasado", error);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void ValidateCreateMatch_WithInvalidGoals_ShouldReturnFalse(int goals)
    {
        // Arrange
        var dto = new CreateMatchDto(
            "Real Madrid",
            "Barcelona",
            DateTime.UtcNow.AddDays(7),
            "Stadium",
            goals,
            0
        );

        // Act
        var (isValid, error) = MatchValidator.ValidateCreateMatch(dto);

        // Assert
        Assert.False(isValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(50)]
    [InlineData(100)]
    public void ValidateCreateMatch_WithValidGoals_ShouldReturnTrue(int goals)
    {
        // Arrange
        var dto = new CreateMatchDto(
            "Real Madrid",
            "Barcelona",
            DateTime.UtcNow.AddDays(7),
            "Stadium",
            goals,
            goals
        );

        // Act
        var (isValid, error) = MatchValidator.ValidateCreateMatch(dto);

        // Assert
        Assert.True(isValid);
    }
}
