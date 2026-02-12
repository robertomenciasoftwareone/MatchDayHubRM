namespace MatchDayHub.Presentation.Models;

/// <summary>
/// Modelo estándar de respuesta de error
/// </summary>
public class ErrorResponse
{
    /// <summary>
    /// Código del error
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Mensaje de error
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Detalles adicionales del error
    /// </summary>
    public Dictionary<string, string[]>? Details { get; set; }

    /// <summary>
    /// Timestamp del error
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// ID de trace para debugging
    /// </summary>
    public string? TraceId { get; set; }
}
