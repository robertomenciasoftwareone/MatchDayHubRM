namespace MatchDayHub.Application.UseCases;

using MatchDayHub.Domain.Ports;

public class DeleteMatchUseCase
{
    private readonly IMatchRepository _repository;

    public DeleteMatchUseCase(IMatchRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }
}
