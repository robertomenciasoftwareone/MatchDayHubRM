namespace MatchDayHub.Application.DTOs;

/// <summary>
/// DTO para crear un nuevo producto
/// </summary>
public record CreateProductDto(string Name, decimal Price, int FootballPlayerId);
