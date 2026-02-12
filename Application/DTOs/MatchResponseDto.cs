namespace MatchDayHub.Application.DTOs;

/// <summary>
/// DTO para la respuesta de un partido
/// </summary>
public record MatchResponseDto(int Id, string HomeTeam, string AwayTeam, DateTime Date, string Stadium, int HomeGoals, int AwayGoals);
