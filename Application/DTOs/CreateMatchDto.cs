namespace MatchDayHub.Application.DTOs;

/// <summary>
/// DTO para crear un nuevo partido
/// </summary>
public record CreateMatchDto(string HomeTeam, string AwayTeam, DateTime Date, string Stadium, int HomeGoals, int AwayGoals);
