using ESP.Application.DTOS;

namespace ESP.Application.UseCases.Interfaces;

public interface IGetFormatByIdUseCase
{
    Task<FormatDto> Execute(int id);
}
