namespace MatchDayHub.Domain.Entities;

/// <summary>
/// Representa un jugador de fútbol
/// </summary>
public class FootballPlayer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int ShirtNumber { get; set; }
    public string Position { get; set; } = string.Empty;
    public int Popularity { get; set; }
}
