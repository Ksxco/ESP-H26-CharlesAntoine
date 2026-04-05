using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESP.Application.UseCases.Interfaces;

public interface IRegisterTournamentUseCase
{
    public Task Execute(int tournoiId, int userId, int? equipeId);
}
