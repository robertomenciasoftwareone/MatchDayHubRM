namespace MatchDayHub.Application.UseCases;

using MatchDayHub.Domain.Ports;

/// <summary>
/// Caso de uso para eliminar un jugador de fútbol
/// </summary>
public class DeleteFootballPlayerUseCase
{
    private readonly IFootballPlayerRepository _repository;

    public DeleteFootballPlayerUseCase(IFootballPlayerRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }
}
