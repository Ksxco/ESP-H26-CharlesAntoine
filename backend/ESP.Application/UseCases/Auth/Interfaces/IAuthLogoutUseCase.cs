using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESP.Application.UseCases.Interfaces;

public interface IAuthLogoutUseCase
{
    Task Execute(string refreshToken);
}
