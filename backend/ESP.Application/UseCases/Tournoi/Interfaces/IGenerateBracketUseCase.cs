using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESP.Application.UseCases.Interfaces;

public interface IGenerateBracketUseCase
{
    public Task Execute(int tournoiId, string typeBracket);
}
