using Microsoft.AspNetCore.Mvc; 
using pcr_agent_backend.DTOs; 
using pcr_agent_backend.Services.Interfaces; 

namespace pcr_agent_backend.Controllers; 


[ApiController]
[Route("api/[controller]")]
public class SimulazioneController : ControllerBase
{
    // Dipendenza verso il service che contiene la logica di business
    private readonly ISimulazioneService _simulazioneService;

    // Costruttore con dependency injection
    public SimulazioneController(ISimulazioneService simulazioneService)
    {
        _simulazioneService = simulazioneService; // Iniettiamo il servizio
    }

    // Endpoint HTTP POST: api/simulazione/start
    // Serve per avviare la simulazione
    [HttpPost("start")]
    public IActionResult StartSimulation([FromBody] StartSimulazioneDto dto)
    {
        // [FromBody] → il DTO viene deserializzato dal JSON della request

        // Chiamiamo il service per avviare la simulazione
        // "out errore" contiene eventuale messaggio di errore funzionale
        var successo = _simulazioneService.AvviaSimulazione(dto, out string errore);

        // Se il service segnala fallimento → HTTP 400 Bad Request
        if (!successo)
        {
            // Restituiamo un oggetto JSON con il messaggio
            return BadRequest(new { messaggio = errore });
        }

        // Se tutto ok → HTTP 200 con messaggio informativo
        return Ok(new { messaggio = "Simulazione avviata con successo in background." });
    }

    // Endpoint HTTP POST: api/simulazione/stop/{apparatoId}
    // Ferma la simulazione del singolo apparato indicato.
    [HttpPost("stop/{apparatoId:int}")]
    public IActionResult StopSimulation(int apparatoId)
    {
        var fermata = _simulazioneService.FermaSimulazione(apparatoId);

        // Idempotente: 200 anche se non c'era nulla da fermare, con messaggio diverso.
        return Ok(new
        {
            messaggio = fermata
                ? $"Simulazione apparato {apparatoId} fermata."
                : $"Nessuna simulazione attiva per apparato {apparatoId}."
        });
    }
}