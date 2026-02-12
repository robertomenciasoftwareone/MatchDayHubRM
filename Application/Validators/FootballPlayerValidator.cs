namespace MatchDayHub.Application.Validators;

using MatchDayHub.Application.DTOs;

/// <summary>
/// Validador para CreateFootballPlayerDto
/// </summary>
public static class FootballPlayerValidator
{
    public static (bool IsValid, string Error) ValidateCreatePlayer(CreateFootballPlayerDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return (false, "Name es requerido");

        if (dto.Name.Length < 3)
            return (false, "Name debe tener al menos 3 caracteres");

        if (dto.Name.Length > 100)
            return (false, "Name no puede exceder 100 caracteres");

        if (dto.ShirtNumber < 1 || dto.ShirtNumber > 99)
            return (false, "ShirtNumber debe estar entre 1 y 99");

        if (string.IsNullOrWhiteSpace(dto.Position))
            return (false, "Position es requerido");

        var validPositions = new[] { "Forward", "Midfielder", "Defender", "Goalkeeper" };
        if (!validPositions.Contains(dto.Position))
            return (false, $"Position debe ser uno de: {string.Join(", ", validPositions)}");

        if (dto.Popularity < 1 || dto.Popularity > 10)
            return (false, "Popularity debe estar entre 1 y 10");

        return (true, "");
    }
}
