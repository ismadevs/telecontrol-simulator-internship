using Microsoft.AspNetCore.Mvc;
using pcr_agent_backend.DTOs;
using pcr_agent_backend.Services.Interfaces;

namespace pcr_agent_backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VariabiliController : ControllerBase 
{
    private readonly IVariabileService _variabileService;

    public VariabiliController(IVariabileService variabileService)
    {
        _variabileService = variabileService;
    }

    // --- GET CHE CHIAMERÀ IL FRONTEND ---
    // URL: http://localhost:5096/api/Variabili/template/{deviceType}
    [HttpGet("template/{deviceType}")]
    public ActionResult<IEnumerable<VariabileDto>> GetByTemplate(string deviceType)
    {
        var variabili = _variabileService.GetByDeviceType(deviceType);
        return Ok(variabili);
    }

    // --- POST CHE CHIAMERÀ IL FRONTEND ---
    // URL: http://localhost:5096/api/Variabili
    [HttpPost]
    public ActionResult<VariabileDto> Add([FromBody] CreaVariabileDto dto)
    {
        var result = _variabileService.Add(dto, out string errore);
        
        if (result == null)
        {
            // Se fallisce (es. nome vuoto), restituisce un errore 400
            return BadRequest(new { messaggio = errore });
        }
        
        // Se va a buon fine, restituisce un OK 200 con la nuova variabile
        return Ok(result);
    }

    // --- DELETE CHE CHIAMERÀ IL FRONTEND ---
    // URL: http://localhost:5096/api/Variabili/{id}
    [HttpDelete("{id:int}")]
    public ActionResult Delete(int id)
    {
        var successo = _variabileService.Delete(id);

        if (!successo)
        {
            return NotFound(new { messaggio = "Variabile non trovata o impossibile eliminare." });
        }

        // 204 No Content è lo standard per una cancellazione riuscita
        return NoContent();
    }
}