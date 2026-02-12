namespace MatchDayHub.Application.Validators;

using MatchDayHub.Application.DTOs;

/// <summary>
/// Validador para CreateProductDto
/// </summary>
public static class ProductValidator
{
    public static (bool IsValid, string Error) ValidateCreateProduct(CreateProductDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return (false, "Name es requerido");

        if (dto.Name.Length < 3)
            return (false, "Name debe tener al menos 3 caracteres");

        if (dto.Name.Length > 200)
            return (false, "Name no puede exceder 200 caracteres");

        if (dto.Price <= 0)
            return (false, "Price debe ser mayor a 0");

        if (dto.Price > 10000)
            return (false, "Price no puede exceder 10000");

        if (dto.FootballPlayerId <= 0)
            return (false, "FootballPlayerId debe ser un número positivo");

        return (true, "");
    }
}
