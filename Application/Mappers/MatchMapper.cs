namespace MatchDayHub.Application.Mappers;

using MatchDayHub.Domain.Entities;
using MatchDayHub.Application.DTOs;

public static class MatchMapper
{
    public static Match ToDomainEntity(CreateMatchDto dto)
    {
        return new Match
        {
            HomeTeam = dto.HomeTeam,
            AwayTeam = dto.AwayTeam,
            Date = dto.Date,
            Stadium = dto.Stadium,
            HomeGoals = dto.HomeGoals,
            AwayGoals = dto.AwayGoals
        };
    }

    public static MatchResponseDto ToResponseDto(Match entity)
    {
        return new MatchResponseDto(
            entity.Id,
            entity.HomeTeam,
            entity.AwayTeam,
            entity.Date,
            entity.Stadium,
            entity.HomeGoals,
            entity.AwayGoals
        );
    }
}
