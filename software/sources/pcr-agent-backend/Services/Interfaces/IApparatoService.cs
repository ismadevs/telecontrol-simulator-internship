using pcr_agent_backend.DTOs;

namespace pcr_agent_backend.Services.Interfaces;

/// Contratto del servizio per la gestione degli Apparati.
public interface IApparatoService
{
    /// Restituisce tutti gli apparati disponibili.
    IEnumerable<ApparatoDto> GetAll(string? search = null);

    // Aggiunge un nuovo apparato dopo validazione.
    // Restituisce il DTO del nuovo apparato se tutto va bene.
    // Restituisce null se la validazione fallisce, con il motivo in 'errore'.
    ApparatoDto? Add(CreaApparatoDto dto, out string errore);
}