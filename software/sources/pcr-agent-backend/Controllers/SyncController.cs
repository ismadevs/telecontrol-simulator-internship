using Microsoft.AspNetCore.Mvc;
using pcr_agent_backend.Services.Interfaces; // Importiamo l'interfaccia

namespace pcr_agent_backend.Controllers;

[ApiController]
[Route("api/[controller]")] // L'URL sarà: api/Sync
public class SyncController : ControllerBase
{
    private readonly ISyncService _syncService;

    // Chiediamo a .NET di passarci il servizio di sincronizzazione tramite l'interfaccia
    public SyncController(ISyncService syncService)
    {
        _syncService = syncService;
    }

    // Definiamo un endpoint POST all'indirizzo: api/Sync/avvia
    [HttpPost("avvia")]
    public async Task<IActionResult> AvviaSincronizzazione()
    {
        try
        {
            // Chiamiamo il metodo del servizio che fa tutto il lavoro (Login -> Fetch -> Save)
            var risultato = await _syncService.EseguiSincronizzazioneAsync();
            
            // Restituiamo il messaggio di successo
            return Ok(new { messaggio = risultato });
        }
        catch (System.Exception ex)
        {
            // Se qualcosa va storto (es. server di Simone offline), restituiamo l'errore
            return StatusCode(500, $"Errore durante la sincronizzazione: {ex.Message}");
        }
    }
}