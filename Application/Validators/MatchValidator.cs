namespace MatchDayHub.Application.Validators;

using MatchDayHub.Application.DTOs;

/// <summary>
/// Validador para CreateMatchDto
/// </summary>
public static class MatchValidator
{
    public static (bool IsValid, string Error) ValidateCreateMatch(CreateMatchDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.HomeTeam))
            return (false, "HomeTeam es requerido");

        if (string.IsNullOrWhiteSpace(dto.AwayTeam))
            return (false, "AwayTeam es requerido");

        if (string.IsNullOrWhiteSpace(dto.Stadium))
            return (false, "Stadium es requerido");

        if (dto.HomeTeam == dto.AwayTeam)
            return (false, "HomeTeam y AwayTeam no pueden ser iguales");

        if (dto.HomeTeam.Length > 100)
            return (false, "HomeTeam no puede exceder 100 caracteres");

        if (dto.AwayTeam.Length > 100)
            return (false, "AwayTeam no puede exceder 100 caracteres");

        if (dto.Stadium.Length > 150)
            return (false, "Stadium no puede exceder 150 caracteres");

        if (dto.Date < DateTime.UtcNow)
            return (false, "La fecha del partido no puede ser en el pasado");

        if (dto.HomeGoals < 0 || dto.HomeGoals > 100)
            return (false, "HomeGoals debe estar entre 0 y 100");

        if (dto.AwayGoals < 0 || dto.AwayGoals > 100)
            return (false, "AwayGoals debe estar entre 0 y 100");

        return (true, "");
    }
}
