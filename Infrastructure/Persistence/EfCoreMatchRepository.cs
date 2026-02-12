namespace MatchDayHub.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using MatchDayHub.Domain.Entities;
using MatchDayHub.Domain.Ports;
using MatchDayHub.Infrastructure.Data;

/// <summary>
/// Repositorio EF Core para Match
/// Reemplaza InMemoryMatchRepository
/// </summary>
public class EfCoreMatchRepository : IMatchRepository
{
    private readonly MatchDayHubDbContext _context;

    public EfCoreMatchRepository(MatchDayHubDbContext context)
    {
        _context = context;
    }

    public async Task<Match?> GetByIdAsync(int id)
    {
        return await _context.Matches.FindAsync(id);
    }

    public async Task<IEnumerable<Match>> GetAllAsync()
    {
        return await _context.Matches.ToListAsync();
    }

    public async Task<int> CreateAsync(Match match)
    {
        _context.Matches.Add(match);
        await _context.SaveChangesAsync();
        return match.Id;
    }

    public async Task UpdateAsync(Match match)
    {
        _context.Matches.Update(match);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var match = await GetByIdAsync(id);
        if (match != null)
        {
            _context.Matches.Remove(match);
            await _context.SaveChangesAsync();
        }
    }
}
