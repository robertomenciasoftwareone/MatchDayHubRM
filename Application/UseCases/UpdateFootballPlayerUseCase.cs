namespace MatchDayHub.Application.UseCases;

using MatchDayHub.Domain.Entities;
using MatchDayHub.Domain.Ports;

/// <summary>
/// Caso de uso para actualizar un jugador de fútbol
/// </summary>
public class UpdateFootballPlayerUseCase
{
    private readonly IFootballPlayerRepository _repository;

    public UpdateFootballPlayerUseCase(IFootballPlayerRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(FootballPlayer player)
    {
        await _repository.UpdateAsync(player);
    }
}
