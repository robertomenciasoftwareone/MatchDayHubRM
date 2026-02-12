using MatchDayHub.Application.DTOs;
using MatchDayHub.Application.Validators;
using Xunit;

namespace MatchDayHub.Tests.Application.Validators;

public class FootballPlayerValidatorTests
{
    [Fact]
    public void ValidateCreatePlayer_WithValidData_ShouldReturnTrue()
    {
        // Arrange
        var dto = new CreateFootballPlayerDto("Cristiano Ronaldo", 7, "Forward", 10);

        // Act
        var (isValid, error) = FootballPlayerValidator.ValidateCreatePlayer(dto);

        // Assert
        Assert.True(isValid);
        Assert.Empty(error);
    }

    [Fact]
    public void ValidateCreatePlayer_WithNullName_ShouldReturnFalse()
    {
        // Arrange
        var dto = new CreateFootballPlayerDto(null!, 7, "Forward", 10);

        // Act
        var (isValid, error) = FootballPlayerValidator.ValidateCreatePlayer(dto);

        // Assert
        Assert.False(isValid);
        Assert.Contains("Name", error);
    }

    [Fact]
    public void ValidateCreatePlayer_WithNameTooShort_ShouldReturnFalse()
    {
        // Arrange
        var dto = new CreateFootballPlayerDto("CR", 7, "Forward", 10);

        // Act
        var (isValid, error) = FootballPlayerValidator.ValidateCreatePlayer(dto);

        // Assert
        Assert.False(isValid);
        Assert.Contains("3 caracteres", error);
    }

    [Fact]
    public void ValidateCreatePlayer_WithNameTooLong_ShouldReturnFalse()
    {
        // Arrange
        var longName = new string('A', 101);
        var dto = new CreateFootballPlayerDto(longName, 7, "Forward", 10);

        // Act
        var (isValid, error) = FootballPlayerValidator.ValidateCreatePlayer(dto);

        // Assert
        Assert.False(isValid);
        Assert.Contains("100 caracteres", error);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    public void ValidateCreatePlayer_WithInvalidShirtNumber_ShouldReturnFalse(int shirtNumber)
    {
        // Arrange
        var dto = new CreateFootballPlayerDto("Cristiano Ronaldo", shirtNumber, "Forward", 10);

        // Act
        var (isValid, error) = FootballPlayerValidator.ValidateCreatePlayer(dto);

        // Assert
        Assert.False(isValid);
        Assert.Contains("ShirtNumber", error);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(50)]
    [InlineData(99)]
    public void ValidateCreatePlayer_WithValidShirtNumber_ShouldReturnTrue(int shirtNumber)
    {
        // Arrange
        var dto = new CreateFootballPlayerDto("Cristiano Ronaldo", shirtNumber, "Forward", 10);

        // Act
        var (isValid, error) = FootballPlayerValidator.ValidateCreatePlayer(dto);

        // Assert
        Assert.True(isValid);
    }

    [Fact]
    public void ValidateCreatePlayer_WithInvalidPosition_ShouldReturnFalse()
    {
        // Arrange
        var dto = new CreateFootballPlayerDto("Cristiano Ronaldo", 7, "Legend", 10);

        // Act
        var (isValid, error) = FootballPlayerValidator.ValidateCreatePlayer(dto);

        // Assert
        Assert.False(isValid);
        Assert.Contains("Forward, Midfielder, Defender, Goalkeeper", error);
    }

    [Theory]
    [InlineData("Forward")]
    [InlineData("Midfielder")]
    [InlineData("Defender")]
    [InlineData("Goalkeeper")]
    public void ValidateCreatePlayer_WithValidPosition_ShouldReturnTrue(string position)
    {
        // Arrange
        var dto = new CreateFootballPlayerDto("Cristiano Ronaldo", 7, position, 10);

        // Act
        var (isValid, error) = FootballPlayerValidator.ValidateCreatePlayer(dto);

        // Assert
        Assert.True(isValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void ValidateCreatePlayer_WithInvalidPopularity_ShouldReturnFalse(int popularity)
    {
        // Arrange
        var dto = new CreateFootballPlayerDto("Cristiano Ronaldo", 7, "Forward", popularity);

        // Act
        var (isValid, error) = FootballPlayerValidator.ValidateCreatePlayer(dto);

        // Assert
        Assert.False(isValid);
        Assert.Contains("Popularity", error);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    [InlineData(10)]
    public void ValidateCreatePlayer_WithValidPopularity_ShouldReturnTrue(int popularity)
    {
        // Arrange
        var dto = new CreateFootballPlayerDto("Cristiano Ronaldo", 7, "Forward", popularity);

        // Act
        var (isValid, error) = FootballPlayerValidator.ValidateCreatePlayer(dto);

        // Assert
        Assert.True(isValid);
    }
}
