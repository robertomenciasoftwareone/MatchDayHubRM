namespace MatchDayHub.Application.UseCases;

using MatchDayHub.Domain.Entities;
using MatchDayHub.Domain.Ports;

/// <summary>
/// Caso de uso para crear un nuevo jugador de fútbol
/// </summary>
public class CreateFootballPlayerUseCase
{
    private readonly IFootballPlayerRepository _repository;

    public CreateFootballPlayerUseCase(IFootballPlayerRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> ExecuteAsync(FootballPlayer player)
    {
        return await _repository.CreateAsync(player);
    }
}
