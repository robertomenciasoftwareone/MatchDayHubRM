namespace MatchDayHub.Infrastructure.Persistence;

using MatchDayHub.Domain.Entities;
using MatchDayHub.Domain.Ports;

public class InMemoryMatchRepository : IMatchRepository
{
    private readonly List<Match> _matches = new();
    private int _nextId = 1;

    public Task<Match?> GetByIdAsync(int id)
    {
        var match = _matches.FirstOrDefault(m => m.Id == id);
        return Task.FromResult(match);
    }

    public Task<IEnumerable<Match>> GetAllAsync()
    {
        return Task.FromResult(_matches.AsEnumerable());
    }

    public Task<int> CreateAsync(Match match)
    {
        match.Id = _nextId++;
        _matches.Add(match);
        return Task.FromResult(match.Id);
    }

    public Task UpdateAsync(Match match)
    {
        var existingMatch = _matches.FirstOrDefault(m => m.Id == match.Id);
        if (existingMatch != null)
        {
            existingMatch.HomeTeam = match.HomeTeam;
            existingMatch.AwayTeam = match.AwayTeam;
            existingMatch.Date = match.Date;
            existingMatch.Stadium = match.Stadium;
            existingMatch.HomeGoals = match.HomeGoals;
            existingMatch.AwayGoals = match.AwayGoals;
        }
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        var match = _matches.FirstOrDefault(m => m.Id == id);
        if (match != null)
        {
            _matches.Remove(match);
        }
        return Task.CompletedTask;
    }
}
