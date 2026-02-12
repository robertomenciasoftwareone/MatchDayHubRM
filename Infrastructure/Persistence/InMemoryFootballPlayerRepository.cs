namespace MatchDayHub.Infrastructure.Persistence;

using MatchDayHub.Domain.Entities;
using MatchDayHub.Domain.Ports;

/// <summary>
/// Repositorio en memoria para FootballPlayer
/// </summary>
public class InMemoryFootballPlayerRepository : IFootballPlayerRepository
{
    private readonly List<FootballPlayer> _players = new();
    private int _nextId = 1;

    public Task<FootballPlayer?> GetByIdAsync(int id)
    {
        var player = _players.FirstOrDefault(p => p.Id == id);
        return Task.FromResult(player);
    }

    public Task<IEnumerable<FootballPlayer>> GetAllAsync()
    {
        return Task.FromResult(_players.AsEnumerable());
    }

    public Task<int> CreateAsync(FootballPlayer player)
    {
        player.Id = _nextId++;
        _players.Add(player);
        return Task.FromResult(player.Id);
    }

    public Task UpdateAsync(FootballPlayer player)
    {
        var existingPlayer = _players.FirstOrDefault(p => p.Id == player.Id);
        if (existingPlayer != null)
        {
            existingPlayer.Name = player.Name;
            existingPlayer.ShirtNumber = player.ShirtNumber;
            existingPlayer.Position = player.Position;
            existingPlayer.Popularity = player.Popularity;
        }
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        var player = _players.FirstOrDefault(p => p.Id == id);
        if (player != null)
        {
            _players.Remove(player);
        }
        return Task.CompletedTask;
    }
}
