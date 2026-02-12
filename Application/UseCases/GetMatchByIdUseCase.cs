namespace MatchDayHub.Application.UseCases;

using MatchDayHub.Domain.Entities;
using MatchDayHub.Domain.Ports;

public class GetMatchByIdUseCase
{
    private readonly IMatchRepository _repository;

    public GetMatchByIdUseCase(IMatchRepository repository)
    {
        _repository = repository;
    }

    public async Task<Match?> ExecuteAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }
}
