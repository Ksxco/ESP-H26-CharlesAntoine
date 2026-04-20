using ESP.Application.DTOS;

namespace ESP.Application.UseCases.Interfaces;

public interface ICreateUtilisateurUseCase
{
    Task<CreateUtilisateurDto> Execute(CreateUtilisateurDto utilisateurDto);
}
