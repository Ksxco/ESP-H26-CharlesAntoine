using ESP.Application.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESP.Application.UseCases.Interfaces;

public interface IAuthRefreshUseCase
{
    Task<AuthRefresh> Execute(string refreshToken);
}
