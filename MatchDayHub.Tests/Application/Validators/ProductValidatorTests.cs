using MatchDayHub.Application.DTOs;
using MatchDayHub.Application.Validators;
using Xunit;

namespace MatchDayHub.Tests.Application.Validators;

public class ProductValidatorTests
{
    [Fact]
    public void ValidateCreateProduct_WithValidData_ShouldReturnTrue()
    {
        // Arrange
        var dto = new CreateProductDto("Camiseta CR7", 99.99m, 1);

        // Act
        var (isValid, error) = ProductValidator.ValidateCreateProduct(dto);

        // Assert
        Assert.True(isValid);
        Assert.Empty(error);
    }

    [Fact]
    public void ValidateCreateProduct_WithNullName_ShouldReturnFalse()
    {
        // Arrange
        var dto = new CreateProductDto(null!, 99.99m, 1);

        // Act
        var (isValid, error) = ProductValidator.ValidateCreateProduct(dto);

        // Assert
        Assert.False(isValid);
        Assert.Contains("Name", error);
    }

    [Fact]
    public void ValidateCreateProduct_WithNameTooShort_ShouldReturnFalse()
    {
        // Arrange
        var dto = new CreateProductDto("AB", 99.99m, 1);

        // Act
        var (isValid, error) = ProductValidator.ValidateCreateProduct(dto);

        // Assert
        Assert.False(isValid);
        Assert.Contains("3 caracteres", error);
    }

    [Fact]
    public void ValidateCreateProduct_WithNameTooLong_ShouldReturnFalse()
    {
        // Arrange
        var longName = new string('A', 201);
        var dto = new CreateProductDto(longName, 99.99m, 1);

        // Act
        var (isValid, error) = ProductValidator.ValidateCreateProduct(dto);

        // Assert
        Assert.False(isValid);
        Assert.Contains("200 caracteres", error);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void ValidateCreateProduct_WithZeroOrNegativePrice_ShouldReturnFalse(decimal price)
    {
        // Arrange
        var dto = new CreateProductDto("Camiseta", price, 1);

        // Act
        var (isValid, error) = ProductValidator.ValidateCreateProduct(dto);

        // Assert
        Assert.False(isValid);
        Assert.Contains("mayor a 0", error);
    }

    [Fact]
    public void ValidateCreateProduct_WithPriceTooHigh_ShouldReturnFalse()
    {
        // Arrange
        var dto = new CreateProductDto("Camiseta", 10001m, 1);

        // Act
        var (isValid, error) = ProductValidator.ValidateCreateProduct(dto);

        // Assert
        Assert.False(isValid);
        Assert.Contains("10000", error);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ValidateCreateProduct_WithInvalidPlayerId_ShouldReturnFalse(int playerId)
    {
        // Arrange
        var dto = new CreateProductDto("Camiseta", 99.99m, playerId);

        // Act
        var (isValid, error) = ProductValidator.ValidateCreateProduct(dto);

        // Assert
        Assert.False(isValid);
        Assert.Contains("FootballPlayerId", error);
    }

    [Theory]
    [InlineData(0.01)]
    [InlineData(50.00)]
    [InlineData(10000.00)]
    public void ValidateCreateProduct_WithValidPrice_ShouldReturnTrue(decimal price)
    {
        // Arrange
        var dto = new CreateProductDto("Camiseta", price, 1);

        // Act
        var (isValid, error) = ProductValidator.ValidateCreateProduct(dto);

        // Assert
        Assert.True(isValid);
    }
}
