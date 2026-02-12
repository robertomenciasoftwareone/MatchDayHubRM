namespace MatchDayHub.Application.DTOs;

/// <summary>
/// DTO para la respuesta de un producto
/// </summary>
public record ProductResponseDto(int Id, string Name, decimal Price, int FootballPlayerId, string? PlayerName);
