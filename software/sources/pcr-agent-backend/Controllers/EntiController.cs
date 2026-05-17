using Microsoft.AspNetCore.Mvc;
using pcr_agent_backend.DTOs;
using pcr_agent_backend.Services.Interfaces;

namespace pcr_agent_backend.Controllers;

[ApiController]
[Route("api/enti")]
public class EntiController : ControllerBase
{
    // Il controller conosce SOLO l'interfaccia, mai il servizio concreto.
    // ASP.NET inietta automaticamente l'implementazione giusta (Dependency Injection).
    private readonly IEnteService _enteService;

    // Dependency Injection
    public EntiController(IEnteService enteService)
    {
        _enteService = enteService;
    }

    /// GET api/apparati/{apparatoId}/enti — Lista tutti gli enti di un apparato specifico.
    // MODIFICA: Usata rotta assoluta (inizia con /) per mantenere la gerarchia RESTful (Nested Resource)
    // pur stando all'interno di EntiController.
    [HttpGet("/api/apparati/{apparatoId:int}/enti")]
    public IActionResult GetByApparatoId(int apparatoId)
    {
        var enti = _enteService.GetByApparatoId(apparatoId);
    
        return Ok(enti); // 200 + lista JSON
    }

    /// POST api/enti - Aggiunge un nuovo ente.
    /// Riceve i dati dal frontend nel body della richiesta,
    /// delega la validazione al service e traduce il risultato in codici HTTP.
    // MODIFICA: Rinominato in 'Add' per seguire lo standard di ApparatiController
    [HttpPost]
    public IActionResult Add([FromBody] CreaEnteDto dto) 
    {
        // [FromBody] dice ad ASP.NET di leggere i dati dal body della richiesta
        // (non dall'URL come farebbe una GET)

        try
        {
            // Delega tutta la logica al service — il controller non valida mai direttamente
            // NOTA: Assicurati di rinominare il metodo in 'Add' anche nell'interfaccia e nel service
            var creato = _enteService.Add(dto, out string errore);

            // Se Add restituisce null la validazione è fallita
            // 400 Bad Request — dati non validi (nome vuoto, caratteri speciali, duplicato)
            if (creato is null)
                return BadRequest(new { successo = false, messaggio = errore });

            // 201 Created — ente creato con successo
            // Restituisce il nuovo ente al frontend che lo aggiunge
            // direttamente alla lista senza fare un'altra GET
            return CreatedAtAction(nameof(GetByApparatoId), new { apparatoId = dto.ApparatoId }, creato);
        }
        catch (Exception ex)
        {
            // 500 Internal Server Error — errore imprevisto lato server
            // Il messaggio tecnico va in ex.Message (visibile solo in sviluppo)
            return StatusCode(500, new { successo = false, messaggio = "Errore interno del server.", dettaglio = ex.Message });
        }
    }

    /// PUT api/enti/{id} - Modifica un ente esistente (Nome e Template).
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] ModificaEnteDto dto)
    {
        try
        {
            var aggiornato = _enteService.Update(id, dto, out string errore);

            if (aggiornato is null)
            {
                // Gestione semantica degli errori
                if (errore.Contains("non è stato trovato"))
                {
                    return NotFound(new { successo = false, messaggio = errore });
                }
                
                return BadRequest(new { successo = false, messaggio = errore });
            }

            // 200 OK — ente aggiornato con successo
            return Ok(aggiornato);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { successo = false, messaggio = "Errore interno del server.", dettaglio = ex.Message });
        }
    }

    // DELETE api/enti/{id} - Elimina un ente e i suoi figli.
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        try
        {
            var successo = _enteService.Delete(id, out string errore);

            if (!successo)
            {
                if (errore.Contains("non è stato trovato"))
                    return NotFound(new { successo = false, messaggio = errore });

                // Restituisce 400 Bad Request se l'eliminazione è bloccata dai figli
                return BadRequest(new { successo = false, messaggio = errore });
            }

            // 204 No Content — eliminazione riuscita, non restituiamo nulla nel body
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { successo = false, messaggio = "Errore interno del server.", dettaglio = ex.Message });
        }
    }
}