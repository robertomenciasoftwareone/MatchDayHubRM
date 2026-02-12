namespace MatchDayHub.Domain.Ports;

using MatchDayHub.Domain.Entities;

public interface IMatchRepository
{
    Task<Match?> GetByIdAsync(int id);
    Task<IEnumerable<Match>> GetAllAsync();
    Task<int> CreateAsync(Match match);
    Task UpdateAsync(Match match);
    Task DeleteAsync(int id);
}
