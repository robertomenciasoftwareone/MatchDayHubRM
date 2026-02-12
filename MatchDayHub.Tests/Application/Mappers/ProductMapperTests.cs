using MatchDayHub.Application.DTOs;
using MatchDayHub.Application.Mappers;
using MatchDayHub.Domain.Entities;
using Xunit;

namespace MatchDayHub.Tests.Application.Mappers;

public class ProductMapperTests
{
    [Fact]
    public void ToDomainEntity_WithValidDto_ShouldReturnProduct()
    {
        // Arrange
        var dto = new CreateProductDto("Camiseta CR7", 99.99m, 1);

        // Act
        var product = ProductMapper.ToDomainEntity(dto);

        // Assert
        Assert.NotNull(product);
        Assert.Equal("Camiseta CR7", product.Name);
        Assert.Equal(99.99m, product.Price);
        Assert.Equal(1, product.FootballPlayerId);
    }

    [Fact]
    public void ToResponseDto_WithValidEntity_ShouldReturnResponseDto()
    {
        // Arrange
        var product = new Product
        {
            Id = 1,
            Name = "Camiseta CR7",
            Price = 99.99m,
            FootballPlayerId = 1,
            FootballPlayer = new FootballPlayer
            {
                Id = 1,
                Name = "Cristiano Ronaldo",
                ShirtNumber = 7,
                Position = "Forward",
                Popularity = 10
            }
        };

        // Act
        var response = ProductMapper.ToResponseDto(product);

        // Assert
        Assert.NotNull(response);
        Assert.Equal(1, response.Id);
        Assert.Equal("Camiseta CR7", response.Name);
        Assert.Equal(99.99m, response.Price);
        Assert.Equal(1, response.FootballPlayerId);
        Assert.Equal("Cristiano Ronaldo", response.PlayerName);
    }

    [Fact]
    public void ToResponseDto_WithNullPlayer_ShouldReturnNullPlayerName()
    {
        // Arrange
        var product = new Product
        {
            Id = 1,
            Name = "Camiseta",
            Price = 99.99m,
            FootballPlayerId = 1,
            FootballPlayer = null
        };

        // Act
        var response = ProductMapper.ToResponseDto(product);

        // Assert
        Assert.Null(response.PlayerName);
    }

    [Fact]
    public void BidirectionalMapping_ShouldPreserveData()
    {
        // Arrange
        var originalDto = new CreateProductDto("Botas CR7", 149.99m, 1);

        // Act
        var entity = ProductMapper.ToDomainEntity(originalDto);
        entity.Id = 1;
        var responseDto = ProductMapper.ToResponseDto(entity);

        // Assert
        Assert.Equal(originalDto.Name, responseDto.Name);
        Assert.Equal(originalDto.Price, responseDto.Price);
        Assert.Equal(originalDto.FootballPlayerId, responseDto.FootballPlayerId);
    }

    [Theory]
    [InlineData(1, "Product 1")]
    [InlineData(2, "Product 2")]
    [InlineData(100, "Product 100")]
    public void ToDomainEntity_WithDifferentPrices_ShouldMapCorrectly(int id, string name)
    {
        // Arrange
        var dto = new CreateProductDto(name, id * 10m, id);

        // Act
        var product = ProductMapper.ToDomainEntity(dto);

        // Assert
        Assert.Equal(name, product.Name);
        Assert.Equal(id * 10m, product.Price);
        Assert.Equal(id, product.FootballPlayerId);
    }
}
