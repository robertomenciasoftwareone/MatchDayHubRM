namespace MatchDayHub.Domain.Ports;

using MatchDayHub.Domain.Entities;

/// <summary>
/// Puerto para las operaciones de persistencia de jugadores de fútbol
/// </summary>
public interface IFootballPlayerRepository
{
    Task<FootballPlayer?> GetByIdAsync(int id);
    Task<IEnumerable<FootballPlayer>> GetAllAsync();
    Task<int> CreateAsync(FootballPlayer player);
    Task UpdateAsync(FootballPlayer player);
    Task DeleteAsync(int id);
}
