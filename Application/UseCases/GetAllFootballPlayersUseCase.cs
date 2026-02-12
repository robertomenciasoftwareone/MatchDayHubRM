namespace MatchDayHub.Application.UseCases;

using MatchDayHub.Domain.Entities;
using MatchDayHub.Domain.Ports;

/// <summary>
/// Caso de uso para obtener todos los jugadores de fútbol
/// </summary>
public class GetAllFootballPlayersUseCase
{
    private readonly IFootballPlayerRepository _repository;

    public GetAllFootballPlayersUseCase(IFootballPlayerRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<FootballPlayer>> ExecuteAsync()
    {
        return await _repository.GetAllAsync();
    }
}
