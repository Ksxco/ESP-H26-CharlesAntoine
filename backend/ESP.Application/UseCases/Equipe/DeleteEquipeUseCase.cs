using ESP.Application.Exceptions.Type;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace ESP.Application.UseCases;

public class DeleteEquipeUseCase : IDeleteEquipeUseCase
{
    private readonly IEquipeRepo _equipeRepo;
    private readonly ILogger<DeleteEquipeUseCase> _logger;
    public DeleteEquipeUseCase(IEquipeRepo equipeRepo, ILogger<DeleteEquipeUseCase> logger)
    {
        _equipeRepo = equipeRepo;
        _logger = logger;
    }
    public async Task Execute(int equipeId)
    {
        var equipe = await _equipeRepo.GetById(equipeId);
        if (equipe == null)
        {
            _logger.LogError("Aucune équipe trouvée avec l'ID spécifié.");
            throw new NotFoundException("Aucune équipe trouvée avec l'ID spécifié.");
        }
        _logger.LogInformation("L'équipe a été supprimée");
        await _equipeRepo.Delete(equipeId);
    }
}
