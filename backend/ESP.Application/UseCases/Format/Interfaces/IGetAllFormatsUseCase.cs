using ESP.Application.DTOS.Format;

namespace ESP.Application.UseCases.Interfaces;

public interface IGetAllFormatsUseCase
{
    Task<List<FormatDto>> Execute();
}
