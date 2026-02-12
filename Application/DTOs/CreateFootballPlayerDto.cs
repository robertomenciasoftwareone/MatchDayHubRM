namespace MatchDayHub.Application.DTOs;

/// <summary>
/// DTO para crear un nuevo jugador de fútbol
/// </summary>
public record CreateFootballPlayerDto(string Name, int ShirtNumber, string Position, int Popularity);
