namespace MatchDayHub.Application.UseCases;

using MatchDayHub.Domain.Entities;
using MatchDayHub.Domain.Ports;

public class GetAllMatchesUseCase
{
    private readonly IMatchRepository _repository;

    public GetAllMatchesUseCase(IMatchRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Match>> ExecuteAsync()
    {
        return await _repository.GetAllAsync();
    }
}
