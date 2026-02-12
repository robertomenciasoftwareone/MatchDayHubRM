namespace MatchDayHub.Application.DTOs;

/// <summary>
/// DTO para la respuesta de un jugador de fútbol
/// </summary>
public record FootballPlayerResponseDto(int Id, string Name, int ShirtNumber, string Position, int Popularity);
