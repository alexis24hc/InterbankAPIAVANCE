using Microsoft.AspNetCore.Mvc;
using INTERBANK.API.Models;
using INTERBANK.API.Services;

[ApiController]
[Route("api/[controller]")]
public class PlinController : ControllerBase
{
    private readonly IPlinService _plinService;

    public PlinController(IPlinService plinService)
    {
        _plinService = plinService;
    }

    [HttpPost("enviar")]
    public IActionResult EnviarPlin([FromBody] PlinearRequest request)
    {
        var response = _plinService.ProcesarPlin(request);
        return Ok(response);
    }
}