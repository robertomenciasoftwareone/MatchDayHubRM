namespace MatchDayHub.Application.Mappers;

using MatchDayHub.Domain.Entities;
using MatchDayHub.Application.DTOs;

/// <summary>
/// Mapper para Product
/// </summary>
public static class ProductMapper
{
    public static Product ToDomainEntity(CreateProductDto dto)
    {
        return new Product
        {
            Name = dto.Name,
            Price = dto.Price,
            FootballPlayerId = dto.FootballPlayerId
        };
    }

    public static ProductResponseDto ToResponseDto(Product entity)
    {
        return new ProductResponseDto(
            entity.Id,
            entity.Name,
            entity.Price,
            entity.FootballPlayerId,
            entity.FootballPlayer?.Name
        );
    }
}
