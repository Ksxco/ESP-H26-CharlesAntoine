using ESP.Application.DTOS.Equipe;
using ESP.Application.UseCase;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class EquipeController : ControllerBase
{
    private IEquipeUseCase _equipeUseCase;
    public EquipeController(IEquipeUseCase equipeUseCase)
    {
        _equipeUseCase = equipeUseCase;
    }

    
}
