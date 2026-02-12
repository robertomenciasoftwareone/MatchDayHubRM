namespace MatchDayHub.Application.UseCases;

using MatchDayHub.Domain.Entities;
using MatchDayHub.Domain.Ports;

public class CreateMatchUseCase
{
    private readonly IMatchRepository _repository;

    public CreateMatchUseCase(IMatchRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> ExecuteAsync(Match match)
    {
        return await _repository.CreateAsync(match);
    }
}
