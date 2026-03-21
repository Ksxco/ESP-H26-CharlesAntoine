using ESP.Application.DTOS.Utilisateur;

namespace ESP.Application.UseCases.Interfaces;

public interface ICreateUtilisateurUseCase
{
    Task<CreateUtilisateurDto> Execute(CreateUtilisateurDto utilisateurDto);
}
