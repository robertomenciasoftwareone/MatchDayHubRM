namespace MatchDayHub.Application.Mappers;

using MatchDayHub.Domain.Entities;
using MatchDayHub.Application.DTOs;

/// <summary>
/// Mapper para FootballPlayer
/// </summary>
public static class FootballPlayerMapper
{
    public static FootballPlayer ToDomainEntity(CreateFootballPlayerDto dto)
    {
        return new FootballPlayer
        {
            Name = dto.Name,
            ShirtNumber = dto.ShirtNumber,
            Position = dto.Position,
            Popularity = dto.Popularity
        };
    }

    public static FootballPlayerResponseDto ToResponseDto(FootballPlayer entity)
    {
        return new FootballPlayerResponseDto(
            entity.Id,
            entity.Name,
            entity.ShirtNumber,
            entity.Position,
            entity.Popularity
        );
    }
}
