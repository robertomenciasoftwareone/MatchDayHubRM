namespace MatchDayHub.Application.UseCases;

using MatchDayHub.Domain.Entities;
using MatchDayHub.Domain.Ports;

/// <summary>
/// Caso de uso para obtener un jugador de fútbol por ID
/// </summary>
public class GetFootballPlayerByIdUseCase
{
    private readonly IFootballPlayerRepository _repository;

    public GetFootballPlayerByIdUseCase(IFootballPlayerRepository repository)
    {
        _repository = repository;
    }

    public async Task<FootballPlayer?> ExecuteAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }
}
