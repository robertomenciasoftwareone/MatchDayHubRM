namespace MatchDayHub.Application.UseCases;

using MatchDayHub.Domain.Entities;
using MatchDayHub.Domain.Ports;

public class UpdateMatchUseCase
{
    private readonly IMatchRepository _repository;

    public UpdateMatchUseCase(IMatchRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(Match match)
    {
        await _repository.UpdateAsync(match);
    }
}
