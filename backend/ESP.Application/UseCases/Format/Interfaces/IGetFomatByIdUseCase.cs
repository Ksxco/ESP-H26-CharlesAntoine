using ESP.Application.DTOS.Format;

namespace ESP.Application.UseCases.Interfaces;

public interface IGetFormatByIdUseCase
{
    Task<FormatDto> Execute(int id);
}
