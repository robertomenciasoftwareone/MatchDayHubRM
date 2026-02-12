namespace MatchDayHub.Domain.Entities;

/// <summary>
/// Representa un producto de tienda relacionado con un jugador de fútbol
/// </summary>
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int FootballPlayerId { get; set; }
    public FootballPlayer? FootballPlayer { get; set; }
}
