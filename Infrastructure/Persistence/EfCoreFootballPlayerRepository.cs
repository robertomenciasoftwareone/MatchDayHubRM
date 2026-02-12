namespace MatchDayHub.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using MatchDayHub.Domain.Entities;
using MatchDayHub.Domain.Ports;
using MatchDayHub.Infrastructure.Data;

/// <summary>
/// Repositorio EF Core para FootballPlayer
/// Reemplaza InMemoryFootballPlayerRepository
/// </summary>
public class EfCoreFootballPlayerRepository : IFootballPlayerRepository
{
    private readonly MatchDayHubDbContext _context;

    public EfCoreFootballPlayerRepository(MatchDayHubDbContext context)
    {
        _context = context;
    }

    public async Task<FootballPlayer?> GetByIdAsync(int id)
    {
        return await _context.FootballPlayers.FindAsync(id);
    }

    public async Task<IEnumerable<FootballPlayer>> GetAllAsync()
    {
        return await _context.FootballPlayers.ToListAsync();
    }

    public async Task<int> CreateAsync(FootballPlayer player)
    {
        _context.FootballPlayers.Add(player);
        await _context.SaveChangesAsync();
        return player.Id;
    }

    public async Task UpdateAsync(FootballPlayer player)
    {
        _context.FootballPlayers.Update(player);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var player = await GetByIdAsync(id);
        if (player != null)
        {
            _context.FootballPlayers.Remove(player);
            await _context.SaveChangesAsync();
        }
    }
}
