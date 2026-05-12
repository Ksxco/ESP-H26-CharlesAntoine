using ESP.Application.Exceptions.Type;
using ESP.Application.UseCases.Interfaces;
using ESP.Domain.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESP.Application.UseCases;

public class DeleteEquipeUseCase : IDeleteEquipeUseCase
{
    private readonly IEquipeRepo _equipeRepo;
    public DeleteEquipeUseCase(IEquipeRepo equipeRepo)
    {
        _equipeRepo = equipeRepo;
    }
    public async Task Execute(int equipeId)
    {
        var equipe = await _equipeRepo.GetById(equipeId);
        if (equipe == null)
        {
            throw new NotFoundException("Aucune équipe trouvée avec l'ID spécifié.");
        }
        await _equipeRepo.Delete(equipeId);
    }
}
