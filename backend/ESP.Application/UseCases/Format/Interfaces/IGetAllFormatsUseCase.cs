using ESP.Application.DTOS;

namespace ESP.Application.UseCases.Interfaces;

public interface IGetAllFormatsUseCase
{
    Task<List<FormatDto>> Execute();
}
