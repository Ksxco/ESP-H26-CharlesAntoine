using ESP.Application.DTOS.Format;

namespace ESP.Application.UseCases;

public interface IGetAllFormatsUseCase
{
    Task<List<FormatDto>> Execute();
}
