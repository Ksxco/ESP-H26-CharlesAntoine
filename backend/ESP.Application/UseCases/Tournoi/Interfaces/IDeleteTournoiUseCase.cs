namespace ESP.Application.UseCases.Interfaces;

public interface IDeleteTournoiUseCase
{
    public Task Execute(int tournoiId);
}
