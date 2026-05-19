using ESP.Application.DTOS;

namespace ESP.Application.UseCases.Interfaces;

public interface IGenerateBracketUseCase
{
    public Task<BracketDto> Execute(int tournoiId, string typeBracket);
}
