namespace ESP.Application.UseCases.Interfaces;

public interface IGenerateBracketUseCase
{
    public Task Execute(int tournoiId, string typeBracket);
}
