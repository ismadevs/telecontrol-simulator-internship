using Microsoft.AspNetCore.Mvc;
using pcr_agent_backend.DTOs;
using pcr_agent_backend.Services.Interfaces;

namespace pcr_agent_backend.Controllers;

[ApiController]
[Route("api/apparati")]
public class ApparatiController : ControllerBase
{
    // Il controller conosce SOLO l'interfaccia, mai il servizio concreto.
    // ASP.NET inietta automaticamente l'implementazione giusta (Dependency Injection).
    private readonly IApparatoService _apparatoService;

    // Dependency Injection
    public ApparatiController(IApparatoService apparatoService)
    {
        _apparatoService = apparatoService;
    }

    /// GET api/apparati — Lista tutti gli apparati.
    [HttpGet]
    public IActionResult GetAll([FromQuery] string? search) // Prende 'search' dalla query string
    {
        var apparati = _apparatoService.GetAll(search);
        return Ok(apparati); // 200 + lista JSON
    }

    /// POST api/apparati — Aggiunge un nuovo apparato.
    /// Riceve i dati dal frontend nel body della richiesta,
    /// delega la validazione al service e traduce il risultato in codici HTTP.
    [HttpPost]
    public IActionResult Add([FromBody] CreaApparatoDto dto)
    {
        // [FromBody] dice ad ASP.NET di leggere i dati dal body della richiesta
        // (non dall'URL come farebbe una GET)

        try
        {
            // Delega tutta la logica al service — il controller non valida mai direttamente
            var creato = _apparatoService.Add(dto, out string errore);

            // Se Add restituisce null la validazione è fallita
            // 400 Bad Request — dati non validi (nome vuoto, caratteri speciali, duplicato)
            if (creato is null)
                return BadRequest(new { successo = false, messaggio = errore });

            // 201 Created — apparato creato con successo
            // Restituisce il nuovo apparato al frontend che lo aggiunge
            // direttamente alla lista senza fare un'altra GET
            return CreatedAtAction(nameof(GetAll), new { id = creato.Id }, creato);
        }
        catch (Exception ex)
        {
            // 500 Internal Server Error — errore imprevisto lato server
            // Il messaggio tecnico va in ex.Message (visibile solo in sviluppo)
            return StatusCode(500, new { successo = false, messaggio = "Errore interno del server.", dettaglio = ex.Message });
        }
    }
}